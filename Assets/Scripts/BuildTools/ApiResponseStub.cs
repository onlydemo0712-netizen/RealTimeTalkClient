using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;
using XPlan.Net;


namespace Granden.ElderCareAI
{
    public static class ApiResponseStub
    {
        static private Dictionary<string, WebResponseData> apiResponseDict = new();

        static public WebResponseData GetWebResponseData(WebRequestBase webRequestBase)
        {
            if (!apiResponseDict.ContainsKey(webRequestBase.GetType().Name))
            {
                return null;
            }

            return apiResponseDict[webRequestBase.GetType().Name];
        }

        static public void Init()
        {
            string imgUrl   = "https://greatwigstorage.blob.core.windows.net/web/%E6%9C%83%E5%93%A1%E7%94%9F%E6%97%A5%E7%A6%AE%E5%9C%96%E7%89%87.png";
            string clickUrl = "https://www.google.com.tw";

            List<UpdateBannerResponse> ubr = new List<UpdateBannerResponse>();

            for(int i = 0; i < 10; ++i)
            {
                int randBanner = Random.Range(1, 4);

                ubr.Add(new UpdateBannerResponse(
                    "123",
                    infoType: Random.Range(0, 2),
                    bannerType: randBanner,
                    title: "aaaaa",
                    content: randBanner == 1? imgUrl : randBanner == 2?"Trigger string " + i: randBanner == 3? clickUrl : ""
                ));
            }

            List<ChatRoleResponse> crr = new List<ChatRoleResponse>();

            for (int i = 0; i < 4; ++i)
            {
                crr.Add(new ChatRoleResponse(
                    roleId: "role_id_" + i,
                    modelId: "Male",
                    roleName: "Mock Role " + i,
                    description: "This is a description for Mock Role " + i,
                    isMale: i % 2 == 0,
                    speakFirst: i % 2 != 0
                ));
            }

            apiResponseDict.Add(typeof(LoginAPI).Name, JsonMock(new LoginResponse("tokennnnnnnnnnnnnnnnnnnnnnnnnnnnn", true))); // 0 表示success
            apiResponseDict.Add(typeof(RequestUserDataAPI).Name, JsonMock(new UserDataResponse("aaaaa")));
            apiResponseDict.Add(typeof(UpdateBannerAPI).Name, JsonMock(ubr.ToArray()));
            apiResponseDict.Add(typeof(RequestChatRoleAPI).Name, JsonMock(crr.ToArray()));
        }

        static private WebResponseData JsonMock(object obj)
        {
            return new WebResponseData(
                "application/json",
                JsonConvert.SerializeObject(obj),
                null
            );
        }
    }
}