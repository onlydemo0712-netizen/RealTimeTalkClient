using UnityEngine;

using XPlan;
using XPlan.OpenAI;

namespace Granden.ElderCareAI
{
    public class ChatSystem : SystemBase
    {
        [SerializeField] RealTimeChatClient aiRealTimeChat;
        [SerializeField] RealTimeAudioPlayer audioPlayer;

        protected override void OnInitialLogic()
        {
            // UseCase
            RegisterLogic(new InitConversationUseCase());
            RegisterLogic(new ConversationConnectionUseCase(aiRealTimeChat));
            RegisterLogic(new ConversationPlayerUseCase(audioPlayer));
            
            // ViewModel
            RegisterLogic(new ConversationViewModel());
            RegisterLogic(new BackToLobbyViewModel());
        }
    }
}