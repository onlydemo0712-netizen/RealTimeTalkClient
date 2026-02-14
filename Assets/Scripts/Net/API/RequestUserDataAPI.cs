using Newtonsoft.Json;
using System;

using XPlan.Net;

namespace Granden.ElderCareAI
{
    public class RequestUserDataAPI : GetWebRequest
    {
        public RequestUserDataAPI(string accessToken)
        {
            SetUrl(NetConfig.ApiUrl + ApiDefine.UserData);
            AddHeader("Authorization", $"Bearer {accessToken}");
        }
    }
}
