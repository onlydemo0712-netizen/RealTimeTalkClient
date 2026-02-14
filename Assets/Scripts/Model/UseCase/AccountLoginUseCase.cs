using System;
using System.Threading.Tasks;
using XPlan;

namespace Granden.ElderCareAI
{    
    public class AccountLoginUseCase : LogicComponent
    {
        /**************************
         * Notify 觸發
         * ***********************/
        [NotifyHandler]
        public async void AccountLogin(AccountLoginMsg msg)
        {
            // 依照輸入資料判斷是否可登入
            IAuthRepository authRepo    = GetService<IAuthRepository>();
            LoginResult loginResult     = (LoginResult)await authRepo.Login(msg.accountName);
            
            if(loginResult != LoginResult.Success)
            {
                // 不成功就直接回傳 
                return;
            }

            // 登入成功 就去拿取 userdata
            UserData userData = await RequestUserData();
            if(!userData.IsValid())
            {
                // 邏輯上到不了這邊
                msg.InvokeResult(LoginResult.HasNoUserData);
            }
            else
            {
                IUserRepository userRepo    = GetService<IUserRepository>();
                userRepo.User               = userData;

                msg.InvokeResult(LoginResult.Success);
            }
        }

        [NotifyHandler]
        public async void SkipLogin(SkipLoginMsg msg)
        {
            UserData userData = await RequestUserData();

            msg.InvokeResult(userData.IsValid());
        }        

        /**************************
         * 其他
         * ***********************/
        private async Task<UserData> RequestUserData()
        {
            // 利用Access token 去要使用者資料
            IUserRepository userRepo    = GetService<IUserRepository>();
            IAuthRepository authRepo    = GetService<IAuthRepository>();

            return await userRepo.RequestUserData(authRepo.AccessToken);
        }
    }
}