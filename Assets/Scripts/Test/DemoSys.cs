using UnityEngine;
using XPlan;
using XPlan.Utility;

namespace Granden.ElderCareAI.Demo
{
    public class DemoSys : SystemBase
    {
        protected override void OnInitialLogic()
        {
            
        }

        /**********************
         * 測試代碼
         * ********************/
        [ContextMenu("更換ID")]
        private void ChangeID()
        {
            IUserRepository userRepo = ServiceLocator.GetService<IUserRepository>();
            userRepo.User.id = "123456";
        }

        [ContextMenu("Add Test Banner")]
        private void AddDemoBanner()
        {
            string imgUrl   = "https://greatwigstorage.blob.core.windows.net/web/%E6%9C%83%E5%93%A1%E7%94%9F%E6%97%A5%E7%A6%AE%E5%9C%96%E7%89%87.png";
            string clickUrl = "https://www.google.com.tw";

            BannerType randType = (BannerType)Random.Range(1, 4);

            switch (randType)
            {
                case BannerType.ImageInfo:
                    new AddBannerMsg(BannerType.BannerInfo, "GGYY", randType, imgUrl).Send();
                    break;
                case BannerType.TextInfo:
                    new AddBannerMsg(BannerType.BannerInfo, "GGYY", randType, "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA").Send();
                    break;
                case BannerType.UrlInfo:
                    new AddBannerMsg(BannerType.BannerInfo, "GGYY", randType, clickUrl).Send();
                    break;
            }
        }

        [ContextMenu("Add Chat Role")]
        private void AddChatRole()
        {
            string roleID   = "Male1";
            string modelId  = "Male";
            string name     = "草擬馬";
            string desc     = "45歲";
            bool bMale      = true;

            new AddChatRoleMsg(roleID, modelId, name, desc, bMale).Send();
        }

        private static bool bBlockState = false;

        [ContextMenu("Change Block State")]
        private void ChangeBlockState()
        {
            bBlockState = !bBlockState;

            new ChangeBlockStateMsg(bBlockState).Send();
        }

        //[ContextMenu("使用者說話")]
        //private void UserSpeak()
        //{
        //    new SpeechRequestedMsg("使用者說話", SpeechState.User).Send();
        //}

        //[ContextMenu("AI說話")]
        //private void AISpeak()
        //{
        //    new SpeechRequestedMsg("AI說話", SpeechState.AI).Send();
        //}

        //[ContextMenu("沒人說話")]
        //private void NoOneSpeak()
        //{
        //    new SpeechRequestedMsg("", SpeechState.None).Send();
        //}

        private static int NumOfSentences = 0;

        [ContextMenu("當前句數")]
        private void ChangeNumOfSentences()
        {
            new ChangeNumOfSentencesMsg(++NumOfSentences).Send();
        }
    }
}