using UnityEngine;

using XPlan;
using XPlan.Net;
using XPlan.Scenes;
using XPlan.UI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class OptionViewModel : ViewModelBase
    {
        // Option View
        private ObservableProperty<string> id               = new ObservableProperty<string>("");
        private ObservableProperty<bool> optionViewVisible  = new ObservableProperty<bool>(false);
        private ObservableProperty<string> version          = new("");

        // Logout View
        private ObservableProperty<bool> logoutViewVisible  = new(false);
        private ObservableProperty<bool> logOutState        = new(false);
        private ObservableProperty<string> idInput          = new("");

        public OptionViewModel()
        {   
            IVersionRepository repo = ServiceLocator.GetService<IVersionRepository>();

            if (repo != null)
            {
                version.Value = repo.versionInfo.Version;
            }
        }

        /**********************
         * Notify 觸發
         * ********************/
        [NotifyHandler]
        public void UserIdChange(AfterAuthDoneMsg msg)
        {
            // 初始化 repository 表示已經拿到user id了
            IUserRepository userRepo    = GetService<IUserRepository>();
            id.Value                    = userRepo.User.id;
        }

        /**********************
         * OptionView 觸發
         * ********************/
        [ButtonBinding]
        [Tracker]
        public void OnCloseClick()
        {
            optionViewVisible.Value = false;
        }

        [ButtonBinding]
        [Tracker]
        public void OnLogoutClick()
        {
            Debug.LogWarning("OnLogoutClick");

            // option view
            optionViewVisible.Value = false;

            // logout view
            logoutViewVisible.Value = true;
            idInput.Value           = "";
        }

        /**************************
         * LogoutView 觸發
         * ***********************/
        [ButtonBinding]
        [Tracker]
        public void OnConfirmClick()
        {
            Debug.LogWarning("OnConfirmClick");
            logoutViewVisible.Value = false;

            // 清除 UserData 與 AccessToken
            SendMsg<ClearUserDataMsg>();
            SceneController.Instance.ChangeTo(SceneType.LoginScene);
        }

        [ButtonBinding]
        [Tracker]
        public void OnCancelClick()
        {
            Debug.LogWarning("OnCancelClick");
            logoutViewVisible.Value = false;
        }

        [ButtonBinding]
        [Tracker]
        public void OnCloseLogoutClick()
        {
            Debug.LogWarning("OnCloseLogoutClick");
            logoutViewVisible.Value = false;
        }

        [InputTfBinding]
        [Tracker]
        public void OnIdInputModify(string s)
        {
            logOutState.Value = s == id.Value;
        }

        /**********************
         * TopPanelView 觸發
         * ********************/
        [ButtonBinding]
        [Tracker]
        public void OnOptionClick()
        {
            optionViewVisible.Value = true;
        }
    }
}