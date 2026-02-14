using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class LogoutView : ViewBase<OptionViewModel>
    {
        [I18NView("CheckToLogout")]
        [SerializeField] private Text titleTxt;
        [I18NView("LogoutTip")]
        [SerializeField] private Text tipTxt;
        [I18NView("confirm")]
        [SerializeField] private Text confirmTxt;
        [I18NView("cancel")]
        [SerializeField] private Text cancelTxt;
        
        [SerializeField] private InputField idInputTxt;
        [SerializeField] private Button confirmBtn;
        [SerializeField] private Button cancelBtn;
        [SerializeField] private Button closeLogoutBtn;      
        
        [ObBinding]
        public void OnLogOutStateChange(bool b)
        {
            confirmBtn.interactable = b;
        }
    }
}
