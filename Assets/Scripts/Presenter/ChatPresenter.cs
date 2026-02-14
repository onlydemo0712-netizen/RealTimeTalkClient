using XPlan;
using XPlan.OpenAI;

namespace Granden.ElderCareAI
{
    public class ChatPresenter : LogicComponent
    {
        private IAIRealTimeChat chatClient;

        public ChatPresenter(IAIRealTimeChat chatClient)
        {
            if (chatClient == null)
                return;

            this.chatClient     = chatClient;
            chatClient.WsUrl    = NetConfig.WebsocketUrl;

            AddUIListener<bool>(UIRequest.SwitchMic, (b) =>
            {
                chatClient.OnMicClicked();
            });

            chatClient.aiTextDelta      += ReceiveAIOutput;
            chatClient.userTextDelta    += ReceiveUserOutput;
        }

        protected override void OnDispose(bool bAppQuit)
        {
            if (chatClient == null)
                return;

            chatClient.aiTextDelta      -= ReceiveAIOutput;
            chatClient.userTextDelta    -= ReceiveUserOutput;
        }

        private void ReceiveAIOutput(string aiSpeakStr)
        {
            DirectCallUI<ChatInfo>(UICommand.ChatInfo, new ChatInfo()
            {
                chatStr         = aiSpeakStr,
                bIsUserSpeak    = false
            });
        }

        private void ReceiveUserOutput(string userSpeakStr)
        {
            DirectCallUI<ChatInfo>(UICommand.ChatInfo, new ChatInfo()
            {
                chatStr         = userSpeakStr,
                bIsUserSpeak    = true
            });
        }
    }
}
