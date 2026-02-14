using UnityEngine;
using UnityEngine.UI;

using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class ChatInfo
    {
        public string chatStr;
        public bool bIsUserSpeak;
    }

    public class ChatUI : UIBase
    {
        [SerializeField] Toggle micToggle;
        [SerializeField] ScrollRect chatScroll;
        [SerializeField] Transform anchorTransform;
        [SerializeField] GameObject userChatItemPerfab;
        [SerializeField] GameObject aiChatItemPerfab;

        private void Awake()
        {
            RegisterToggle(UIRequest.SwitchMic, micToggle);

            ListenCall<ChatInfo>(UICommand.ChatInfo, ShowChatInfo);
        }

        private void ShowChatInfo(ChatInfo info)
        {
            GameObject chatGO = null;

            if (info.bIsUserSpeak)
            {
                chatGO = GameObject.Instantiate(userChatItemPerfab, anchorTransform);
            }
            else
            {
                chatGO = GameObject.Instantiate(aiChatItemPerfab, anchorTransform);
            }

            if (chatGO.TryGetComponent<ChatItem>(out ChatItem item))
            {
                item.SetInfo(info);
            }

            // >>> 自動滾到底部 <<<
            ScrollToBottom();
        }

        private void ScrollToBottom()
        {
            // 先刷新 layout，否則高度還沒更新
            Canvas.ForceUpdateCanvases();

            // 把 normalizedPosition 調為 0 代表底部
            chatScroll.verticalNormalizedPosition = 0f;

            // 再刷新一次保險
            Canvas.ForceUpdateCanvases();
        }

        [ContextMenu("Add Chat")]
        private void AddItem()
        {
            ChatInfo item = new ChatInfo() 
            {
                chatStr         = "XDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDDXDDDDDDDD",
                bIsUserSpeak    = true
            };

            ShowChatInfo(item);
        }
    }
}
