using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using static Granden.ElderCareAI.UpdateBannerAPI;

namespace Granden.ElderCareAI
{
    public class BannerInfo
    {
        // Sport or Health
        public InfoType infoType        = InfoType.SportInfo;
        // Banner or Image or Text or URL
        public BannerType bannerType    = BannerType.None;
        public string bannerInfo        = "";
        public BannerType triggerType   = BannerType.None;
        public string triggerStr        = "";

        public BannerInfo(UpdateBannerResponse response)
        {
            infoType    = (InfoType)response.InfoType;
            bannerType  = BannerType.BannerInfo;
            bannerInfo  = response.Title;
            triggerType = (BannerType)response.BannerType;
            triggerStr  = response.Content;
        }
    }

    public interface IBannerRepository
    {
        void SwithcType(InfoType type);
        List<BannerInfo> GetBannerResponse();
        Task<bool> RequestBannerInfo(string accessToken);
    }
}
