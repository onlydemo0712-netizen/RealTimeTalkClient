using System.Threading.Tasks;
using UnityEngine;
using XPlan;

namespace Granden.ElderCareAI
{    
    public class InitConversationUseCase : LogicComponent
    {
        public InitConversationUseCase()
        {
            InitConversation();
        }

        private void InitConversation()
        {
            IChatRoleRepository chatRoleRepo    = GetService<IChatRoleRepository>();
            IModelRepository modelRepo          = GetService<IModelRepository>();

            if (!chatRoleRepo.TryGetChatRole(out RoleInfo roleInfo))
            {
                return;
            }

            GameObject modelPrefab = modelRepo.GetModelById(roleInfo.modelId);

            SendMsg<CreateChatRoleMsg>(roleInfo, modelPrefab);    
        }
    }
}
