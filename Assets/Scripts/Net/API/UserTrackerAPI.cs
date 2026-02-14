using Newtonsoft.Json;
using System;

using XPlan.Net;

namespace Granden.ElderCareAI
{
    public class UserTrackerAPI : PostWebRequest
    {
        public UserTrackerAPI(string accessToken)
        {
            SetUrl(NetConfig.ApiUrl + ApiDefine.TrackInfo);
            AddHeader("Authorization", $"Bearer {accessToken}");
        }
    }
}
