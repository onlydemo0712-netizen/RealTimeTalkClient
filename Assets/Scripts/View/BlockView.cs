using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class BlockView : ViewBase<BlockViewModel>
    {
        [SerializeField] private Image iconImg;
        [SerializeField] private float rotateSpeed = 90; // 每秒旋轉角度（可自行調）
        private Coroutine rotateCoroutine;
        private Coroutine hideCoroutine;

        /*******************************
         * Ob 的Binding
         * ****************************/
        [ObBinding]
        public void OnBlockTriggerChange(bool b)
        {
            if (b)
            {
                if (hideCoroutine != null)
                {
                    StopCoroutine(hideCoroutine);
                    hideCoroutine = null;
                }

                if (gameObject.activeSelf)
                {
                    if (rotateCoroutine == null)
                        rotateCoroutine = StartCoroutine(RotateEffect(iconImg));

                    return;
                }

                ResetUI();
                gameObject.SetActive(true);

                if (rotateCoroutine == null)
                    rotateCoroutine = StartCoroutine(RotateEffect(iconImg));
            }
            else
            {
                if (!gameObject.activeSelf)
                    return;

                if (hideCoroutine != null)
                    return;

                hideCoroutine = StartCoroutine(HideWhenAllowed());
            }
        }

        private void ResetUI()
        {
            // 旋轉歸零
            iconImg.rectTransform.localRotation = Quaternion.identity;
        }

        private IEnumerator HideWhenAllowed()
        {
            yield return new WaitForSeconds(1f);

            if (rotateCoroutine != null)
            {
                StopCoroutine(rotateCoroutine);
                rotateCoroutine = null;
            }

            gameObject.SetActive(false);
            hideCoroutine = null;
        }

        private IEnumerator RotateEffect(Image iconImg)
        {
            // 初次顯示延遲
            yield return new WaitForSecondsRealtime(0.5f);

            var rect = iconImg.rectTransform;

            while (gameObject.activeSelf)
            {
                yield return null;

                // UI 順時鐘旋轉（Z 軸負方向）
                rect.Rotate(0f, 0f, -rotateSpeed * Time.unscaledDeltaTime);
            }
        }
    }
}
