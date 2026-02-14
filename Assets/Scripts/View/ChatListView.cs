using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class ChatListView : TableViewBase<ChatListViewModel, ChatRoleItemView, ChatRoleItemViewModel>
    {
        [SerializeField] Text numOfSentenceTxt;
        [SerializeField] Image blockImg;

        [ObBinding]
        public void OnOverQuotaWarningChange(bool b)
        {
            numOfSentenceTxt.color = b ? Color.red : Color.black;
            blockImg.gameObject.SetActive(b);
        }
    }
}
