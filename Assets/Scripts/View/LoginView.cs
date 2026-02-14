using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{    
    public class LoginView : ViewBase<LoginViewModel>
    {
        [Header("Localization")]
        [I18NView("Login")]
        [SerializeField] private Text loginBtnText;

        [Header("一般")]
        [SerializeField] private InputField accountTxt;
        [SerializeField] private Button loginBtn;
        [SerializeField] private Text versionTxt;
    }
}