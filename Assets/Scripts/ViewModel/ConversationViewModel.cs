using System;
using System.Collections;
using UnityEngine;
using XPlan;
using XPlan.OpenAI;
using XPlan.Scenes;
using XPlan.UI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class ConversationViewModel : ViewModelBase
    {
        private ObservableProperty<int> numOfSentences          = new ObservableProperty<int>(0);
        private ObservableProperty<string> aiSpeech             = new ObservableProperty<string>("");
        private ObservableProperty<string> userSpeech           = new ObservableProperty<string>("");
        private ObservableProperty<float> currSpeakTimeRatio    = new ObservableProperty<float>(1f);

        // 錄音按鈕顯示 / 可不可按（交給 View 去綁定）
        private ObservableProperty<bool> canRecord              = new ObservableProperty<bool>(true);

        private static float WaitTimeToNext     = 1.5f;
        private static float TypewriterInterval = 0.12f;        // 每個字顯示間隔                                                          
        private static float MaxWaitAIAudio     = 20f;          // 「最多等 AI 語音多久」的時間

        // 暫存這一輪 User / AI 的完整句子
        private string pendingUserSpeech    = null;
        private string pendingAISpeech      = null;

        // 是否正在跑「一輪 User → AI → 等待 → 開啟錄音」流程
        private bool bIsPlayingConversation = false;
        private bool bAiAudioFinished       = false;

        private int _dailyLimit                 = 100;
        private string _lastDayKey              = null;
        private TimeZoneInfo _taiwanTimeZone    = null;
        private bool bIngoreUserSpeech          = false;

        // loop dot
        // 等待提示的基礎文字
        private const string WaitingBaseText    = "...";
        private static float WaitingDotInterval = 0.35f;
        private int _loopCoro                   = -1;
        private bool _bIsLooping                = false;

        private float _speakDuration            = 10f;
        private int _speakTimer                 = -1;

        public ConversationViewModel()
        { }

        /***********************
         * Notify 觸發
         * ********************/
        [NotifyHandler] // for debug
        public void ChangeNumOfSentences(ChangeNumOfSentencesMsg msg)
        {
            ChangeNumOfSentences(msg.numOfSentences);
        }

        [NotifyHandler]
        public void OverQuota(OverQuotaMsg msg)
        {
            StartCoroutine(DailyQuotaExceeded());
        }

        [NotifyHandler]
        public void SpeechRequested(SpeechRequestedMsg msg)
        {
            pendingUserSpeech   = msg.userSpeechStr;
            pendingAISpeech     = msg.aiSpeechStr;

            TryStartConversationFlow();
        }

        [NotifyHandler]
        public void ConversationConnectComplete(ConversationConnectCompleteMsg msg)
        {
            // 關掉阻擋UI
            SendMsg<ChangeBlockStateMsg>(false);

            // 對額度做初始化
            _lastDayKey     = GetDayKeyTaiwan();
            _dailyLimit     = msg.dailyLimit;
            _speakDuration  = Mathf.Clamp(msg.speakDuration, 5f, 30f);

            ChangeNumOfSentences(msg.dailyQuota);

            // 設定是否 AI 先說話
            if (msg.bAIFirst)
            {
                canRecord.Value     = false;
                bIngoreUserSpeech   = true;

                // 加上顯示loop的"..."
                //StartLoadingHint();
            }
        }

        [NotifyHandler]
        public void ConversationConnectError(ConversationConnectErrorMsg msg)
        {
            string errorDescription = GetStr("Key_ErrorHappen") + "\n" + msg.errorStr;

            new ShowDialogue(DialogType.SingleButton, errorDescription, (dummy) =>
            {
                SceneController.Instance.ChangeTo(SceneType.LobbyScene);
            });
        }

        /*****************************************
         * ConversationView 觸發
         * **************************************/
        [ToggleBinding]
        [Tracker]
        public void OnSpeakTrigger(bool b)
        {
            if (!canRecord.Value)
                return;

            if (b)
            {
                SendMsg<RecordRequestedMsg>(RecordState.StartRecord);
                StartSpeakTimer();
            }
            else
            {
                StopSpeakTimer();
                StopRecordAndLockUI();
            }
        }

        /*****************
         * 其他(對話流程)
         * ***************/
        private void ChangeNumOfSentences(int num)
        {
            // 更新使用者說話記數
            numOfSentences.Value = num;

            // 同步到 repository
            IUserRepository userRepository          = ServiceLocator.GetService<IUserRepository>();
            var DailySentenceCounts                 = userRepository.User.DailySentenceCounts;
            DailySentenceCounts[GetDayKeyTaiwan()]  = num;
        }

        /// <summary>
        /// 嘗試啟動一輪 User→AI 顯示流程
        /// 條件：
        /// - 沒有正在播放流程
        /// - User / AI 都有句子（都已經收到）
        /// </summary>
        private void TryStartConversationFlow()
        {
            if (bIsPlayingConversation)
                return;

            //if (string.IsNullOrEmpty(pendingUserSpeech))
            //    return;

            // 有可能出現 user說話沒翻譯出來 但是ai有回話的情形
            if (string.IsNullOrEmpty(pendingAISpeech))
                return;

            // 條件達成，開始一輪播放
            StartCoroutine(ConversationFlowCoroutine(pendingUserSpeech, pendingAISpeech));

            // 這一輪的暫存用掉後清空
            pendingUserSpeech   = null;
            pendingAISpeech     = null;
        }

        /// <summary>
        /// 一輪流程：
        /// 1. 清空畫面
        /// 2. 逐字顯示 User 句子
        /// 3. 等 WaitTimeToNext 秒
        /// 4. 逐字顯示 AI 句子
        /// 5. 等 WaitTimeToNext 秒
        /// 6. 開啟錄音按鈕
        /// </summary>
        private IEnumerator ConversationFlowCoroutine(string userText, string aiText)
        {
            // 移除顯示loop的"..."
            StopLoadingHint();

            // 先清空
            aiSpeech.Value          = "";
            userSpeech.Value        = "";

            bIsPlayingConversation  = true;
            bAiAudioFinished        = false;

            // AI 先說話的情況

            if (!bIngoreUserSpeech)
            {                
                // 1) 句數 +1 與 跨日檢查 必要時 重置句數
                EnsureToday();
                ChangeNumOfSentences(numOfSentences.Value + 1); // 這邊就可以視為使用者這一句完成，做句數統計

                // 2) 先顯示 User（逐字）
                yield return TypewriterCoroutine(userSpeech, userText);

                // 沒有字顯示的話就不需要等待
                if (!string.IsNullOrEmpty(userText))
                {
                    // 3) User 顯示完後，等待一下
                    yield return new WaitForSeconds(WaitTimeToNext);
                }
            }

            bIngoreUserSpeech = false; // 忽略第一次就好

            // ========= 這裡開始：顯示 AI 同時播語音 =========

            // 4) 先丟訊息給 UseCase，請他開始播 AI 語音
            SendMsg<PlayAISpeechMsg>((Action)(() =>
            {
                // 這個 callback 是在 Audio 播完時由 UseCase → RealTimeAudioPlayer 呼回來
                bAiAudioFinished = true;
            }));

            // 5) 再顯示 AI（逐字）
            yield return TypewriterCoroutine(aiSpeech, aiText);

            // 6) AI 顯示完後，等待一下
            yield return new WaitForSeconds(WaitTimeToNext);

            // 7) 等語音播完，或是超過 MaxWaitAIAudio 就放棄等待
            float elapsed = 0f;
            while (!bAiAudioFinished && elapsed < MaxWaitAIAudio)
            {
                elapsed += Time.deltaTime;
                yield return null;  // 每一幀檢查一次
            }

            if (!bAiAudioFinished)
            {
                // ======= 超時：語音那邊可能壞掉了，直接當作結束處理 =======
                LogSystem.Record("[Conversation] AI 語音播放超時，直接開放錄音", LogType.Warning);

                // 通知 UseCase / AudioPlayer 停止播放 & 清 queue
                SendMsg<StopAISpeechMsg>();
            }

            // 開放下一次錄音           
            bIsPlayingConversation = false;

            // 8) 檢查計數 是否超出每日上限
            if (numOfSentences.Value >= _dailyLimit)
            {
                yield return DailyQuotaExceeded();
                yield break;
            }

            canRecord.Value = true;
            //SendMsg<RecordRequestedMsg>(RecordState.StartRecord);

            // 如果在這期間，又收到了下一輪的 User / AI，就再啟動下一輪
            //TryStartConversationFlow();
        }

        /// <summary>
        /// 打字機效果：逐字寫入到 ObservableProperty<string>
        /// </summary>
        private IEnumerator TypewriterCoroutine(ObservableProperty<string> targetProp, string fullText)
        {
            if (string.IsNullOrEmpty(fullText))
            {
                targetProp.Value = "";
                yield break;
            }

            targetProp.Value = "";

            for (int i = 0; i < fullText.Length; i++)
            {
                targetProp.Value += fullText[i];
                yield return new WaitForSeconds(TypewriterInterval);
            }
        }

        /*================================
         * 跨日處理
         * ===============================*/
        private void EnsureToday()
        {
            string todayKey = GetDayKeyTaiwan();

            if (_lastDayKey == todayKey)
                return;

            // ===== 跨日 =====
            _lastDayKey = todayKey;

            // 清零
            ChangeNumOfSentences(0);
        }

        private string GetDayKeyTaiwan()
        {
            var taiwanNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, GetTaiwanTimeZone());
            return taiwanNow.ToString("yyyyMMdd");
        }

        private TimeZoneInfo GetTaiwanTimeZone()
        {
            if (_taiwanTimeZone == null)
            {
                _taiwanTimeZone = TimeZoneInfo.CreateCustomTimeZone
                    (
                        "Taiwan",
                        TimeSpan.FromHours(8),
                        "Taiwan Time",
                        "Taiwan Time"
                    );
            }

            return _taiwanTimeZone;
        }

        /*================================
         * 額度處理
         * ===============================*/
        private IEnumerator DailyQuotaExceeded()
        {
            yield return new WaitUntil(() => !bIsPlayingConversation);

            // 額度用盡，跳對話框通知
            new ShowDialogue(DialogType.SingleButton, GetStr("Key_DailyQuotaExceeded"), (dummy) =>
            {
                SceneController.Instance.ChangeTo(SceneType.LobbyScene);
            });
            // 鎖住錄音按鈕
            canRecord.Value = false;
        }

        /*================================
         * loop dot
         * ===============================*/
        private void StartLoadingHint(string baseText = WaitingBaseText)
        {
            _bIsLooping = true;

            // 避免重複啟動
            if (_loopCoro != -1)
                StopCoroutine(_loopCoro);

            _loopCoro = StartCoroutine(LoadingHintLoop(baseText));
        }

        private IEnumerator LoadingHintLoop(string baseText)
        {
            // 這裡做跳點： . .. ...
            int dotCount = 0;

            while (_bIsLooping)
            {
                dotCount = (dotCount + 1) % 4; // 0~3
                if (dotCount == 0)
                    userSpeech.Value = baseText;          // "..."
                else
                    userSpeech.Value = new string('.', dotCount); // ".", "..", "..."

                yield return new WaitForSeconds(WaitingDotInterval);
            }
        }

        private void StopLoadingHint()
        {
            _bIsLooping = false;

            if (_loopCoro != -1)
            {
                StopCoroutine(_loopCoro);
                _loopCoro = -1;
            }

            userSpeech.Value = "";
        }

        /*====================================
         * 說話記時
         * ===================================*/
        private void StartSpeakTimer()
        {
            // 如果已經有在計時了，先停掉
            StopSpeakTimer();

            _speakTimer = StartCoroutine(TimeToStopSpeak());
        }

        private void StopSpeakTimer()
        {
            if (_speakTimer != -1)
            {
                StopCoroutine(_speakTimer);
                _speakTimer = -1;
            }
        }

        private IEnumerator TimeToStopSpeak()
        {
            DateTime curr   = DateTime.Now;
            DateTime end    = curr.AddSeconds(_speakDuration);

            while (DateTime.Now < end)
            {
                yield return null;
                currSpeakTimeRatio.Value = (float)(DateTime.Now - curr).TotalSeconds / _speakDuration;
            }

            StopRecordAndLockUI();
        }

        private void StopRecordAndLockUI()
        {
            currSpeakTimeRatio.Value    = 1f;
            canRecord.Value             = false;       // 鎖住錄音按鈕
            SendMsg<RecordRequestedMsg>(RecordState.StopRecord);
            StartLoadingHint(); // 加上顯示loop的"..."
        }
    }
}