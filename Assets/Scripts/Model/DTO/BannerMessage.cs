using System;
using System.Collections.Generic;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class AddBannerMsg : MessageBase
    {
        public BannerType bannerType    = BannerType.BannerInfo;
        public string bannerInfo        = "";
        public BannerType triggerType   = 0;
        public string triggerStr        = "";

        public AddBannerMsg(BannerType bannerType, string bannerInfo, BannerType triggerType, string triggerStr)
        {
            this.bannerType     = bannerType;
            this.bannerInfo     = bannerInfo;

            this.triggerType    = triggerType;
            this.triggerStr     = triggerStr;
        }
    }

    public class RequestBannerInfoMsg : MessageBase<List<BannerInfo>>
    {
        public RequestBannerInfoMsg()
        {
        }
    }

    public class RefreshBannerMsg : MessageBase
    {
        public RefreshBannerMsg()
        {
        }
    }

    
}
