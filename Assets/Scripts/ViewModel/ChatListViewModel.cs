using System;
using System.Collections.Generic;
using XPlan;
using XPlan.Observe;
using XPlan.Scenes;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class ChatListViewModel : TableViewModelBase<ChatRoleItemViewModel>
    {
        private ObservableProperty<string> numOfSentence    = new ObservableProperty<string>("");
        private ObservableProperty<bool> overQuotaWarning   = new ObservableProperty<bool>(false);

        public ChatListViewModel()
        {
            IUserRepository userRepo            = GetService<IUserRepository>();
            IChatRoleRepository chatRoleRepo    = GetService<IChatRoleRepository>();

            // 初始化 聊天對象id
            chatRoleRepo.CurrRoleId             = string.Empty;

#if UNITY_EDITOR    // for test
            //if (chatRoleRepo != null)
            //{
            //    chatRoleRepo.AddChatRole(new RoleInfo()
            //    {
            //        id          = "AAA",
            //        modelId     = "Male",
            //        name        = "你爸爸",
            //        description = "35",
            //        bIsMale     = true,
            //        bSpeakFirst = false
            //    });
            //}
#endif //UNITY_EDITOR

            // 索取 聊天對象資訊
            RequestChatList();

            // 初始化 今日句數
            numOfSentence.Value     = GetStr("Key_TalkTimes") + userRepo.GetQuota().ToString();
            overQuotaWarning.Value  = userRepo.IsOverQuota();
        } 

        /********************
         * Notify 觸發
         * *****************/
        [NotifyHandler]
        public void AddChatRole(AddChatRoleMsg msg)
        {
            AddData(new RoleInfo()
            {
                id          = msg.roleId,
                modelId     = msg.modelId,
                name        = msg.roleName,
                description = msg.description,
                bIsMale     = msg.bIsMale
            });
        }

        /********************
         * ChatItem 觸發
         * *****************/
        [ButtonBinding]
        [Tracker]
        public void OnChatRoleClick(ChatRoleItemViewModel viewModel)
        {
            // 設定3D Model資料
            IChatRoleRepository repo    = GetService<IChatRoleRepository>();
            repo.CurrRoleId             = viewModel.RoleId;

            // 轉場
            SceneController.Instance.ChangeTo(SceneType.ChatScene);
        }

        /********************
         * 其他
         * *****************/
        private void AddData(RoleInfo info)
        {
            AddData(new ChatRoleItemViewModel(info));
        }

        private async void RequestChatList()
        {
            List<RoleInfo> infoList = await SendMsg<RequestChatListMsg, List<RoleInfo>>();

            foreach (var info in infoList)
            {
                AddData(info);
            }
        }
    }
}