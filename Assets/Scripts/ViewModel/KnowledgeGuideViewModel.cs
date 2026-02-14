using System;
using System.Collections.Generic;
using UnityEngine;
using XPlan;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class KnowledgeGuideViewModel : TableViewModelBase<BannerItemViewModel>
    {
        public KnowledgeGuideViewModel()
        {
            RequestBannerInfo();
        } 

        /********************
         * Notify 觸發
         * *****************/
        [NotifyHandler]
        public void AddBanner(AddBannerMsg msg)
        {
            AddFirst(new BannerItemViewModel(msg.bannerType, msg.bannerInfo, msg.triggerType, msg.triggerStr));
        }

        [NotifyHandler]
        public void RefreshBanner(RefreshBannerMsg msg)
        {
            ClearData();

            RequestBannerInfo();
        }

        /********************
         * BannerItem 觸發
         * *****************/
        [ButtonBinding]
        [Tracker]
        public void OnOpenBannerClick(BannerItemViewModel viewModel)
        {
            switch (viewModel.triggerType.Value)
            {
                case BannerType.ImageInfo:
                    AddData(new BannerItemViewModel(BannerType.ImageInfo, viewModel.triggerStr, BannerType.None, ""));
                    break;
                case BannerType.TextInfo:
                    AddData(new BannerItemViewModel(BannerType.TextInfo, viewModel.triggerStr, BannerType.None, ""));
                    break;
                case BannerType.UrlInfo:
                    if (viewModel == null || !viewModel.triggerStr.IsValidHttpUrl())
                    {
                        LogSystem.Record($"INFO is null or URL is invalid !!", LogType.Warning);
                        return;
                    }

                    Application.OpenURL(viewModel.triggerStr);
                    break;
            }
        }

        /********************
         * 其他
         * *****************/      
        private async void RequestBannerInfo()
        {
            List<BannerInfo> bannerList = await SendMsg<RequestBannerInfoMsg, List<BannerInfo>>();

            foreach (var info in bannerList)
            {
                AddFirst(new BannerItemViewModel(info.bannerType, info.bannerInfo, info.triggerType, info.triggerStr));
            }
        }
    }
}
