using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using UnityEngine;
using XPlan;

namespace Granden.ElderCareAI
{
    public class ChatRoleRepository : IChatRoleRepository
    {
        private List<RoleInfo> roleList;

        public ChatRoleRepository()
        {
            roleList    = new List<RoleInfo>();
        }

        /****************************
         * 實作IChatRoleRepository
         * *************************/
        public string CurrRoleId { get; set; }

        public bool TryGetChatRole(out RoleInfo info)
        {
            info = null;

            if (roleList.Count == 0 || string.IsNullOrEmpty(CurrRoleId))
            {
                LogSystem.Record($"沒有對應的角色id {CurrRoleId}", LogType.Warning);
                return false;
            }

            info = roleList.FirstOrDefault(e04 => e04.id == CurrRoleId);

            return info != null;
        }

        public async Task<bool> RequestChatRole(string accessToken)
        {
            // 使用API要求聊天對象列表
            ChatRoleResponse[] responses = await new RequestChatRoleAPI(accessToken).SendAsync<ChatRoleResponse[]>();

            ClearData();
            AppendChatRole(responses);
            return true;
        }

        public List<RoleInfo> GetAllChatRoles()
        {
            return roleList;
        }

        public void AddChatRole(RoleInfo info)
        {
            roleList.Add(info);
        }

        /*****************
         * 其他
         * **************/

        private void AppendChatRole(ChatRoleResponse[] responseList)
        {
            foreach (var response in responseList)
            {
                AddChatRole(new RoleInfo()
                {
                    id          = response.RoleId,
                    modelId     = response.ModelId,
                    name        = response.RoleName,
                    description = response.Description,
                    bIsMale     = response.IsMale,
                    bSpeakFirst = response.SpeakFirst,
                    motion      = response.Motion,
                });
            }
        }

        private void ClearData()
        {
            roleList.Clear();
        }        
    }
}