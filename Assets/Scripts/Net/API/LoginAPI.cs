using Newtonsoft.Json;
using System;

using XPlan.Net;

namespace Granden.ElderCareAI
{
    public class LoginAPI : PostWebRequest
    {
        public LoginAPI()
        {
            SetUrl(NetConfig.ApiUrl + ApiDefine.LoginAPI);
            //AddHeader("Authorization", "");
        }
    }
}
