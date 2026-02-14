using XPlan;

namespace Granden.ElderCareAI
{
    public class RequestGuideUseCase : LogicComponent
    {
        [NotifyHandler]
        public void RequestBannerInfo(RequestBannerInfoMsg msg)
        {
            if (!TryGetService<IBannerRepository>(out IBannerRepository bannerRepository))
            {
                msg.InvokeResult(null);
                return;
            }

            var dataList = bannerRepository.GetBannerResponse();
            msg.InvokeResult(dataList);
        }
    }
}
