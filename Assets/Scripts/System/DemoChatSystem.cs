using UnityEngine;

using XPlan;
using XPlan.OpenAI;

namespace Granden.ElderCareAI
{
    public class DemoChatSystem : SystemBase
    {
        [SerializeField] private RealTimeChatClient chatClient;
        protected override void OnInitialLogic()
        {
            RegisterLogic(new ChatPresenter(chatClient));
        }
    }
}