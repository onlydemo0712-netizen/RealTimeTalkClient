using XPlan;

namespace Granden.ElderCareAI
{    
    public class ChatListUseCase : LogicComponent
    {
        [NotifyHandler]
        public void RequestChatList(RequestChatListMsg msg)
        {
            if (!TryGetService<IChatRoleRepository>(out IChatRoleRepository chatRoleRepository))
            {
                msg.InvokeResult(null);
                return;
            }

            var dataList = chatRoleRepository.GetAllChatRoles();
            msg.InvokeResult(dataList);
        }
    }
}
