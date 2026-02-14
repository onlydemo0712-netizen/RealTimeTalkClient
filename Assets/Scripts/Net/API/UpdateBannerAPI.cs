using Newtonsoft.Json;
using System;
using XPlan.Net;

namespace Granden.ElderCareAI
{
    public class UpdateBannerAPI : GetWebRequest
    {
        public UpdateBannerAPI(string accessToken)
        {
            SetUrl(NetConfig.ApiUrl + ApiDefine.UpdateBannerAPI);
            AddHeader("Authorization", $"Bearer {accessToken}");
        }
    }
}