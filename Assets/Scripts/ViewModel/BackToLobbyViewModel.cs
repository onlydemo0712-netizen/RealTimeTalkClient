using System;
using System.Collections.Generic;
using XPlan;
using XPlan.Interface;
using XPlan.Scenes;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class BackToLobbyViewModel : ViewModelBase
    {
        /***********************
         * View 觸發
         * ********************/
        [ButtonBinding]
        [Tracker]
        public void OnBackToClick()
        {
            new ShowDialogue(DialogType.DualButton, "Key_BackToLobby", (result) =>
            {
                if (result == DialogResult.Confirm)
                {
                    // 這裡回大廳 要再切去聊天列表

                    IUserRepository userRepo = GetService<IUserRepository>();
                    if(userRepo != null)
                    {
                        userRepo.lobbyState = BackToLobbyState.InChatList;
                    }

                    SceneController.Instance.ChangeTo(SceneType.LobbyScene);
                }
            });
        }
    }
}