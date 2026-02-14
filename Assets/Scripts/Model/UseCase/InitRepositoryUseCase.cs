using System;
using XPlan;

namespace Granden.ElderCareAI
{    
    public class InitRepositoryUseCase : LogicComponent
    {
        /**************************
         * Notify 觸發
         * ***********************/
        [NotifyHandler]
        public async void RequestInitRepository(AfterAuthDoneMsg msg)
        {
            // 要求聊天列表資訊
            IChatRoleRepository roleRepo    = GetService<IChatRoleRepository>();
            IBannerRepository bannerRepo    = GetService<IBannerRepository>();
            IAuthRepository authRepo        = GetService<IAuthRepository>();

            bool bResult = await roleRepo.RequestChatRole(authRepo.AccessToken);
            
            if (!bResult)
            {
                // 失敗就直接傳回
                msg.InvokeResult(bResult);
                return;
            }

            bResult = await bannerRepo.RequestBannerInfo(authRepo.AccessToken);

            msg.InvokeResult(bResult);
        }

        /**************************
         * 其他
         * ***********************/        
    }
}
