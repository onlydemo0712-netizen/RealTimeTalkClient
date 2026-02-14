using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class OptionView : ViewBase<OptionViewModel>
    {
        [SerializeField] private Button closeBtn;
        [SerializeField] private Button logoutBtn;
        [SerializeField] private Text idTxt;
        [SerializeField] private Text versionTxt;

        [I18NView("Logout")]
        [SerializeField] private Text logOutTxt;        
    }
}
