using XPlan;
using XPlan.Scenes;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class LobbyViewModel : ViewModelBase
    {
        // Lobby View
        private ObservableProperty<bool> shirkTip = new ObservableProperty<bool>(true);

        protected override void OnPostInitial()
        {
            if (!TryGetService<IUserRepository>(out IUserRepository userRepo))
            {
                return;
            }

            switch (userRepo.lobbyState)
            {
                case BackToLobbyState.InChatList:
                    // 直接切換到 聊天列表
                    GotoChatList();
                    userRepo.lobbyState = BackToLobbyState.OnlyLobby;
                    break;
                default:
                    break;
            }
        }

        /**********************
         * Lobby UI 觸發
         * ********************/
        [ButtonBinding]
        [Tracker]
        public void OnChatClick()
        {
            GotoChatList();
        }

        [ButtonBinding]
        [Tracker]
        public void OnSportKnowledgeClick()
        {
            GoToInfoGuide(InfoType.SportInfo);
        }

        [ButtonBinding]
        [Tracker]
        public void OnNutritionKnowledgeClick()
        {
            GoToInfoGuide(InfoType.NutritionInfo);
        }

        [ButtonBinding]
        [Tracker]
        public void OnMedicationKnowledgeClick()
        {
            GoToInfoGuide(InfoType.MedicationInfo);
        }

        [ButtonBinding]
        [Tracker]
        public void OnOtherKnowledgeClick()
        {
            GoToInfoGuide(InfoType.OtherInfo);
        }

        /**********************
         * 其他
         * ********************/
        private void GotoChatList()
        {
            shirkTip.Value = false;

            SceneController.Instance.ChangeTo(SceneType.ChatListScene);
        }

        private void GoToInfoGuide(InfoType infoType)
        {
            shirkTip.Value = false;

            if (!TryGetService<IBannerRepository>(out IBannerRepository bannerRepository))
            {
                return;
            }

            bannerRepository.SwithcType(infoType);

            // 已經在情報宣導場景的話，就直接要求刷新Banner就好
            if(SceneController.Instance.IsInScene(SceneType.InfoGuideScene))
            {
                SendMsg<RefreshBannerMsg>();
            }
            else
            {                
                SceneController.Instance.ChangeTo(SceneType.InfoGuideScene);
            }               
        }
    }
}


