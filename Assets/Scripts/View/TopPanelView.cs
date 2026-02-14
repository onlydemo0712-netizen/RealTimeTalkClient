using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class TopPanelView : ViewBase<OptionViewModel>
    {
        [Header("組件")]
        [SerializeField] private Button optionBtn;
    }
}
