using System.Collections;

using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class LobbyView : ViewBase<LobbyViewModel>
    {
        [Header("I18N")]
        [I18NView("ChooseSomethingToDo")]
        [SerializeField] Text tipText;

        [SerializeField] private Button chatBtn;
        [SerializeField] private Button sportKnowledgeBtn;
        [SerializeField] private Button nutritionKnowledgeBtn;
        [SerializeField] private Button medicationKnowledgeeBtn;
        [SerializeField] private Button otherKnowledgBtn;
        [SerializeField] private Image arrowImg;
        [SerializeField] private GameObject tipGO;
        [SerializeField] private float blinkInterval = 1.2f; // 閃爍間隔秒數

        private Coroutine shirkTipCoroutine;

        private void Start()
        {
            shirkTipCoroutine = StartCoroutine(ShirkTip_Imp());
        }

        private IEnumerator ShirkTip_Imp()
        {
            while (true)
            {
                yield return null;  // 避免陷進無窮迴圈

                arrowImg.gameObject.SetActive(true);
                yield return new WaitForSeconds(blinkInterval);

                arrowImg.gameObject.SetActive(false);
                yield return new WaitForSeconds(blinkInterval);
            }            
        }


        [ObBinding]
        public void OnShirkTipChange(bool b)
        {
            tipGO.SetActive(b);

            if(shirkTipCoroutine != null)
            {
                StopCoroutine(shirkTipCoroutine);
                shirkTipCoroutine = null;
            }

            if(b)
            {
                shirkTipCoroutine = StartCoroutine(ShirkTip_Imp());
            }
        }
    }
}
