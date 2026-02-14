using System;
using System.Threading.Tasks;
using UnityEngine;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class AuthRepository : IAuthRepository
    {
        private const string TokenKey = "AccessToken";

        public string AccessToken
        {
            get => PlayerPrefs.GetString(TokenKey, "");
            set => PlayerPrefs.SetString(TokenKey, value);
        }

        public async Task<LoginResult> Login(string account)
        {
            LoginResponse response =  await new LoginAPI().SendAsync<LoginRequest, LoginResponse>(new LoginRequest() 
            {
                account     = account,
                password    = "1234"
            });

            // 紀錄access token
            if (response.Success)
            {
                AccessToken = response.Token;
            }

            return response.Success? LoginResult.Success: LoginResult.HasNoAccount;

            // 調用API
            //new LoginAPI(account, (response) => 
            //{
            //    bool bSuccess   = response.ResultType == LoginResult.Success;
            //    AccessToken     = bSuccess ? response.AccessToken : "";  // 登入成功的話 就記下Token
            //    finishAction?.Invoke(response.ResultType);
            //});
        }

        public void Clear()
        {
            PlayerPrefs.DeleteKey(TokenKey);
        }
    }
}
