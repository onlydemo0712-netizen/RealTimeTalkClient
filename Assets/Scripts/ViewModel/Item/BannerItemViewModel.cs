using XPlan;

namespace Granden.ElderCareAI
{
    public class BannerItemViewModel : ItemViewModelBase
    {
        // for banner
        public ObservableProperty<BannerType> bannerType    = new(BannerType.BannerInfo);
        public ObservableProperty<BannerType> triggerType   = new(BannerType.BannerInfo);
        public ObservableProperty<string> bannerInfo        = new("");

        // for text
        public ObservableProperty<string> descript          = new("");        

        // for img
        public ObservableProperty<string> picUrl            = new("");

        // fot click
        public ObservableProperty<bool> openBannerVisible   = new(true);
        public string triggerStr;

        public BannerItemViewModel(BannerType bannerType, string bannerInfo, BannerType triggerType, string triggerStr)
        {
            this.bannerType.Value = bannerType;

            switch (bannerType)
            {
                case BannerType.BannerInfo:
                    this.bannerInfo.Value   = bannerInfo;
                    break;
                case BannerType.TextInfo:
                    this.descript.Value     = bannerInfo;
                    break;
                case BannerType.ImageInfo:
                    this.picUrl.Value       = bannerInfo;
                    break;
            }

            this.triggerType.Value          = triggerType;
            this.triggerStr                 = triggerStr;
            this.openBannerVisible.Value    = triggerType == BannerType.BannerInfo || triggerType == BannerType.UrlInfo;
        }
    }
}
