using PCSC.Iso7816;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Granden.ElderCareAI
{
    public class RoleInfo
    {
        public string id            = string.Empty;
        public string modelId       = string.Empty;
        public string name          = string.Empty;
        public string description   = string.Empty;
        public bool bIsMale         = false;
        public bool bSpeakFirst     = false;
        public string motion        = string.Empty;

        public bool IsValid()
        {
            return id != string.Empty;
        }
    }

    public interface IChatRoleRepository
    {
        string CurrRoleId { get; set; }
        bool TryGetChatRole(out RoleInfo info);
        List<RoleInfo> GetAllChatRoles();
        Task<bool> RequestChatRole(string accessToken);
        void AddChatRole(RoleInfo info);
    }
}
