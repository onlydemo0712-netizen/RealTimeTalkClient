using UnityEngine;
using UnityEngine.UI;

namespace Granden.ElderCareAI
{
    public class ChatItem : MonoBehaviour
    {
        [SerializeField] Text chatTxt;
        [SerializeField] float padding = 10f;
        //[SerializeField] Image bgImg;

        public void SetInfo(ChatInfo info)
        {
            chatTxt.text = info.chatStr;

            RefreshHeight();
        }

        public void RefreshHeight()
        {
            RectTransform rect  = GetComponent<RectTransform>();
            float h             = chatTxt.preferredHeight + padding;

            Vector2 size    = rect.sizeDelta;
            size.y          = h;
            rect.sizeDelta  = size;
        }
    }
}
