using XPlan;

namespace Granden.ElderCareAI
{
    public class ChatListSys : SystemBase
    {
        protected override void OnInitialLogic()
        {
            RegisterLogic(new ChatListUseCase());
            RegisterLogic(new ChatListViewModel());
        }
    }
}
