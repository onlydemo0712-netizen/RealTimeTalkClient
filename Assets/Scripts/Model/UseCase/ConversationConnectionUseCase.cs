using Newtonsoft.Json;
using System;
using System.Collections;
using System.Text;
using UnityEngine;
using XPlan;
using XPlan.OpenAI;
using XPlan.Scenes;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    [Serializable]
    public class WelcomePayload
    {
        public string userName;
        public AIInfo aiInfo; 
        public QuotaInfo quota;
        public SpeakInfo speak;
    }

    [Serializable]
    public class SpeakInfo
    {
        public double duration = 10f;
    }

    [Serializable]
    public class AIInfo
    {
        public string roleId;
        public bool bAIFirst;
    }

    [Serializable]
    public class QuotaInfo
    {
        public int dailyLimit;
        public int used;
        public int remaining;
    }

    public class ConversationInfo
    {
        public string userName      = null;
        public int? usedQuota       = null;
        public int? dailyLimit      = null;
        public bool? bAIFirst       = null;
        public float speakDuration  = 10.0f; // 預設每次講話時間

        public bool IsValid()
        {
            return userName != null && usedQuota != null && dailyLimit != null && bAIFirst != null;
        }
    }

    public class ConversationConnectionUseCase : LogicComponent
    {
        private IAIRealTimeChat aiRealTimeChat;
        private RoleInfo roleInfo;
        private ConversationInfo conversationInfo;

        private StringBuilder aiSpeech;
        private StringBuilder userSpeech;

        public ConversationConnectionUseCase(IAIRealTimeChat aiRealTimeChat)
        {
            IAuthRepository authRepo        = GetService<IAuthRepository>();
            IChatRoleRepository roleRepo    = GetService<IChatRoleRepository>();

            if (authRepo == null || roleRepo == null)
            {
                Debug.Assert(false, "Repository failed in ConversationConnectionUseCase!!");
                return;
            }

            conversationInfo            = new ConversationInfo();

            this.aiRealTimeChat         = aiRealTimeChat;
            this.aiRealTimeChat.WsUrl   = NetConfig.WebsocketUrl;

            this.aiRealTimeChat.aiResponseStart     += AiResponseStart;
            this.aiRealTimeChat.aiResponseFinish    += AiResponseFinish;

            this.aiRealTimeChat.userTextDelta       += ReceiveUserTextDelta;
            this.aiRealTimeChat.aiTextDelta         += ReceiveAITextDelta;
            this.aiRealTimeChat.userTextDone        += ReceiveUserTextFinish;
            this.aiRealTimeChat.aiTextDone          += ReceiveAITextFinish;
            this.aiRealTimeChat.otherMessageReceive += ReceiveOtherMessage;
            this.aiRealTimeChat.errorDone           += ErrorReceive;

            this.aiRealTimeChat.onConnected         += OnConnected;
            this.aiRealTimeChat.onConnectError      += OnConnectedError;

            this.aiRealTimeChat.AddHeader("Authorization", $"Bearer {authRepo.AccessToken}");   // 認證用的Token
            this.aiRealTimeChat.AddHeader("ChatRole", roleRepo.CurrRoleId);                     // 聊天對象Id

            this.aiRealTimeChat.Connect();

            // 等待web socket連線
            SendMsg<ChangeBlockStateMsg>(true);

            aiSpeech = new StringBuilder();
            userSpeech = new StringBuilder();
        }

        protected override void OnDispose(bool bAppQuit)
        {
            if (this.aiRealTimeChat == null)
                return;

            this.aiRealTimeChat.Disconnect();

            this.aiRealTimeChat.aiResponseStart     -= AiResponseStart;
            this.aiRealTimeChat.aiResponseFinish    -= AiResponseFinish;

            this.aiRealTimeChat.userTextDelta       -= ReceiveUserTextDelta;
            this.aiRealTimeChat.aiTextDelta         -= ReceiveAITextDelta;
            this.aiRealTimeChat.userTextDone        -= ReceiveUserTextFinish;
            this.aiRealTimeChat.aiTextDone          -= ReceiveAITextFinish;
            this.aiRealTimeChat.otherMessageReceive -= ReceiveOtherMessage;

            this.aiRealTimeChat.onConnected         -= OnConnected;
            this.aiRealTimeChat.onConnectError      -= OnConnectedError;
        }

        /***********************
         * Notify 觸發
         * ********************/
        [NotifyHandler]
        public void SetChatRole(CreateChatRoleMsg msg)
        {
            roleInfo = msg.roleInfo;

            this.aiRealTimeChat.AddHeader("RoleId", roleInfo.id);
        }

        [NotifyHandler]
        public void RecordRequest(RecordRequestedMsg msg)
        {
            // 是否開始錄音
            if (msg.recordState == RecordState.StartRecord)
            {
                aiRealTimeChat.StartRecord();
            }
            else
            {
                aiRealTimeChat.StopRecord();
                aiRealTimeChat.RequestReplyAsync();  // 停止錄音後請求回覆
            }
        }

        /*****************
         * 背景執行處理
         * ***************/
        private void OnEnable()
        {
            AppLifecycleWatcher.OnForegroundChanged += Handle;
        }

        private void OnDisable()
        {
            AppLifecycleWatcher.OnForegroundChanged -= Handle;
        }

        private void Handle(bool isForeground)
        {
            if (!isForeground)
            {                
                if (!aiRealTimeChat.IsConnected()) return;

                // 進背景：關WS
                aiRealTimeChat.Disconnect();
            }
            else
            {                
                if (aiRealTimeChat.IsConnected()) return;

                // 回前景：重連WS
                new ShowDialogue(DialogType.DualButton, "Key_ComebackToConversation", (result) => 
                {
                    switch (result)
                    {
                        case DialogResult.Confirm:
                            aiRealTimeChat.Connect();
                            break;

                        case DialogResult.Cancel:
                            SceneController.Instance.ChangeTo(SceneType.LobbyScene);
                            break;
                    }
                });
            }
        }

        /*****************
         * 其他(連線流程)
         * ***************/
        private void OnConnected()
        {           
            LogSystem.Record("聊天連線完成");
        }

        private void OnConnectedError(string s)
        {
            // 連線失敗 移除 block ui
            SendMsg<ChangeBlockStateMsg>(false);
            SendMsg<ConversationConnectErrorMsg>(s);
        }

        /*****************
         * 其他(對話流程)
         * ***************/
        private void AiResponseStart()
        {
            // nothing to do
        }

        private void AiResponseFinish()
        {
            LogSystem.Record($"<color=#658AFF> Flush Speech </color>");

            SendMsg<SpeechRequestedMsg>(userSpeech.ToString(), aiSpeech.ToString());

            userSpeech.Clear();
            aiSpeech.Clear();
        }

        private void ReceiveUserTextDelta(string s)
        {
            // nothing to do
        }

        private void ReceiveAITextDelta(string s)
        {
            // nothing to do
        }

        private void ReceiveUserTextFinish(string s)
        {
            LogSystem.Record($"<color=#4FC3F7>[User]</color> {s}");
            userSpeech.Append(s);
        }

        private void ReceiveAITextFinish(string s)
        {

            LogSystem.Record($"<color=#FF8A65>[AI]</color> {s}");
            aiSpeech.Append(s);
        }

        private void ReceiveOtherMessage(string type, string payload)
        {
            // 執行階段再決定型態
            var payloadObj = JsonConvert.DeserializeObject<WelcomePayload>(payload);
   
            switch (type)
            {
                case "Welcome":
                    SendMsg<ConversationConnectCompleteMsg>(conversationInfo);
                    break;
                case "QuotaInit":
                    // server傳來的welcome 然後才做這個處理 以及 設定 dailyquota                    
                    conversationInfo.userName       = payloadObj.userName ?? "";
                    conversationInfo.dailyLimit     = payloadObj.quota.dailyLimit;
                    conversationInfo.usedQuota      = payloadObj.quota.used;
                    break;
                case "RoleInit":
                    conversationInfo.bAIFirst       = payloadObj.aiInfo == null ? false : payloadObj.aiInfo.bAIFirst;
                    break;
                case "SpeakInit":
                    conversationInfo.speakDuration  = payloadObj.speak == null ? 10.0f : (float)payloadObj.speak.duration;
                    break;
                case "OverQuota":
                    SendMsg<OverQuotaMsg>();
                    break;
            }
        }

        private void ErrorReceive(string type, string s)
        {
            LogSystem.Record($"ConversationConnectionUseCase Error: {s}", LogType.Error);

            switch (type)
            {
                case "IdleTimeout": // 閒置過久
                    SendMsg<ConversationConnectErrorMsg>(GetStr("Key_TimeoutToZombie"));
                    break;
            }
        }
    }
}
