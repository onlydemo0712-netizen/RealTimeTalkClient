using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Granden.ElderCareAI
{
    public class BannerRepository : IBannerRepository
    {
        private InfoType currType = InfoType.SportInfo;
        private List<BannerInfo> infoList;

        public BannerRepository()
        {
            infoList = new List<BannerInfo>();
        }

        public List<BannerInfo> GetBannerResponse()
        {
            return infoList.Where((e04) => (InfoType)e04.infoType == currType).ToList();
        }

        public async Task<bool> RequestBannerInfo(string accessToken)
        {
            // 索取Banner存入對應的全域Model
            UpdateBannerResponse[] responses = await new UpdateBannerAPI(accessToken).SendAsync<UpdateBannerResponse[]>();

            ClearData();
            AppendBannerData(responses);

            return true;
        }

        public void SwithcType(InfoType type)
        {
            currType = type;
        }

        private void AppendBannerData(UpdateBannerResponse[] responseList)
        {
            foreach (var response in responseList)
            {
                infoList.Add(new BannerInfo(response));
            }
        }

        private void ClearData()
        {
            infoList.Clear();
        }
    }
}
