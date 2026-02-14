using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class BannerItemView : ItemViewBase<BannerItemViewModel>
    {
        [Header("Component")]
        [SerializeField] Button openBannerBtn;
        [SerializeField] Text bannerInfoTxt;
        [SerializeField] Image picInfoImg;
        [SerializeField] Text descriptTxt;
        [SerializeField] Image bannerIcon;

        [SerializeField] float padding = 10f;

        [Header("Item GameObject")]
        [SerializeField] GameObject bannerInfo;
        [SerializeField] GameObject imageInfo;
        [SerializeField] GameObject textInfo;

        [Header("Item Icon")]
        [SerializeField] List<Sprite> iconSprites;

        private static readonly float _originHeight = 230f;

        //protected override void OnDataBound()
        //{
        //    if (_originHeight < 0)
        //    {
        //        RectTransform itemRT    = (RectTransform)transform;
        //        _originHeight           = itemRT.rect.height;
        //    }
        //}

        /*******************************
         * Ob 的Binding
         * ****************************/
        [ObBinding]
        public void OnBannerTypeChange(BannerType bannerType)
        {
            bannerInfo.SetActive(false);
            imageInfo.SetActive(false);
            textInfo.SetActive(false);

            switch (bannerType)
            {
                case BannerType.BannerInfo:
                    bannerInfo.SetActive(true);
                    RestoreOriginSize();
                    break;
                case BannerType.ImageInfo:
                    imageInfo.SetActive(true);
                    break;
                case BannerType.TextInfo:
                    textInfo.SetActive(true);
                    RefreshTextSize();
                    break;
            }
        }

        [ObBinding]
        public void OnTriggerTypeChange(BannerType bannerType)
        {
            int iconIdx = (int)bannerType;

            if (iconSprites == null || !iconSprites.IsValidIndex(iconIdx))
            {
                return;
            }

            bannerIcon.sprite = iconSprites[iconIdx];
        }

        [ObBinding]
        public void OnPicUrlChange(string picUrl)
        {
            ImageUtils.LoadImageFromUrl(picInfoImg, picUrl, (sp) =>
            {
                // item在等待圖片的過程中被回收
                if (!gameObject.activeSelf)
                {
                    RestoreOriginSize();
                    picInfoImg.sprite = null;
                    return;
                }

                RefreshImgSize();
            });
        }

        /*******************************
         * 其他
         * ****************************/

        private void RefreshTextSize()
        {
            // 文字型態需要透過文字去刷新item大小
            if (!textInfo.activeSelf)
            {
                return;
            }

            if (descriptTxt == null)
                return;

            // 先確保 Layout 資訊是最新的
            //（通常不呼叫也可以，這行只是保險）
            LayoutRebuilder.ForceRebuildLayoutImmediate(descriptTxt.rectTransform);

            // 以目前的 RectTransform 寬度計算出文字的最佳高度
            float textHeight        = descriptTxt.preferredHeight;

            // 同步調整外層 Item 的高度
            RectTransform itemRT    = (RectTransform)transform;
            float finalHeight       = textHeight + padding;
            itemRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, finalHeight);

            // 立即重算 Layout
            if (gameObject.activeSelf)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform.parent);
                MarkDirty();
            }
        }

        private void RefreshImgSize()
        {
            if (!imageInfo.activeSelf)
            {
                return;
            }

            if (picInfoImg == null)
                return;

            Sprite sp = picInfoImg.sprite;

            if (sp == null)
                return;

            // 取出 Sprite 的原始大小
            var spriteSize          = sp.rect.size;

            // 取出 Image 在 UI 裡的寬度（通常是 Content 的寬度）
            RectTransform imgRT     = picInfoImg.rectTransform;
            float targetWidth       = imgRT.rect.width;

            // 計算等比例縮放後的高度
            float aspect            = spriteSize.y / spriteSize.x;
            float targetHeight      = targetWidth * aspect;

            // 外層 Item 也要同步調整
            RectTransform itemRT    = (RectTransform)transform;
            float finalHeight       = targetHeight + padding;
            itemRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, finalHeight);

            // 立即重算 Layout
            if (gameObject.activeSelf)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform.parent);
                MarkDirty();
            }
        }

        private void RestoreOriginSize()
        {
            if (_originHeight <= 0)
                return;

            RectTransform itemRT = (RectTransform)transform;
            itemRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _originHeight);

            // 立即重算 Layout
            if (gameObject.activeSelf)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)this.transform.parent);
                MarkDirty();
            }
        }

    }
}
