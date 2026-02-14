using System;
using System.Threading.Tasks;

using XPlan;
using XPlan.Net;
using XPlan.Scenes;
using XPlan.UI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class LoginViewModel : ViewModelBase
    {
        private ObservableProperty<string> account  = new("");
        private ObservableProperty<string> password = new("");
        private ObservableProperty<string> version  = new("");

        public LoginViewModel()
        {
            // 詢問是否 可以跳過Login
            // 離線測試就不需要檢查
            if(WebRequestConfig.Mode == WebRequestMode.Online)
            {
                CheckToSkipLogin();
            }

            IVersionRepository repo = ServiceLocator.GetService<IVersionRepository>();

            if(repo != null)
            {
                version.Value = repo.versionInfo.Version;
            }            
        }

        /**************************
         * UI 觸發
         * ***********************/
        [ButtonBinding]
        [Tracker]
        public async void OnLoginClick()
        {
            const int MinChars = 4;

            if (string.IsNullOrEmpty(account.Value))
            {
                // 顯示錯誤訊息
                new ShowDialogue(DialogType.SingleButton, "Key_AccountIsEmpty");
                return;
            }

            if (account.Value.Length < MinChars)
            {
                // 顯示錯誤訊息
                new ShowDialogue(DialogType.SingleButton, "Key_AccountTooShort");
                return;
            }

            // 確認登入結果           
            LoginResult result = await SendMsg<AccountLoginMsg, LoginResult>(account.Value, password.Value);
            await CheckLoginResult(result);
        }

        /**************************
         * 其他
         * ***********************/
        private async void CheckToSkipLogin()
        {
            bool bCanSkip = await SendMsg<SkipLoginMsg, bool>();
            if (!bCanSkip)
            {
                // 走正常登入流程
                return;
            }

            await CheckLoginResult(LoginResult.Success);
        }

        private async Task CheckLoginResult(LoginResult resultType)
        {
            if(resultType == LoginResult.HasNoAccount)
            {
                new ShowDialogue(DialogType.SingleButton, "Key_HasNoAccount");
            }
            else if(resultType == LoginResult.Success)
            {
                // 要求聊天者列表與Banner資料
                bool bInitResult = await SendMsg<AfterAuthDoneMsg, bool>();

                if (!bInitResult)
                {
                    // 顯示錯誤訊息
                    new ShowDialogue(DialogType.SingleButton, "Key_InitFail");
                    return;
                }

                // 登入流程完成
                SceneController.Instance.ChangeTo(SceneType.LobbyScene);
            }
        }
    }
}