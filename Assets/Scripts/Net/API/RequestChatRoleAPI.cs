using Newtonsoft.Json;
using System;
using XPlan.Net;

namespace Granden.ElderCareAI
{
    public class RequestChatRoleAPI : GetWebRequest
    {
        public RequestChatRoleAPI(string accessToken)
        {
            SetUrl(NetConfig.ApiUrl + ApiDefine.ChatRoleAPI);
            AddHeader("Authorization", $"Bearer {accessToken}");
        }
    }
}