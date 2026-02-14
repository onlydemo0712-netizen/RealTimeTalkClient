namespace Granden.ElderCareAI
{
    public enum SpeechState
    {
        None    = 0,
        AI,
        User,
        CantTalk,
    }

    public enum SceneType
    {
        MainScene       = 0,
        LoginScene, 
        LobbyScene,
        ChatListScene,
        InfoGuideScene,
        ChatScene,
    }

    public enum InfoType
    {
        SportInfo,
        NutritionInfo,
        MedicationInfo,
        OtherInfo
    }

    public enum BannerType
    {
        None        = -1,
        BannerInfo,
        ImageInfo,
        TextInfo,
        UrlInfo,
    }

    public enum LoginResult
    {
        Success,
        HasNoAccount,
        HasNoUserData,
    }

    public static class CommonDefine
    {

    }

    public static class UIRequest
    {
        // Login
        public static readonly string AccountLogin  = "AccountLogin";

        // chat
        public static readonly string SwitchMic     = "SwitchMic";

        //banner
        public static readonly string ClickBanner   = "ClickBanner";
    }

    public static class UICommand
    {
        // Login
        public static readonly string InitAccount   = "InitAccount";

        // chat
        public static readonly string ChatInfo      = "ChatInfo";

        //banner
        public static readonly string InitialBanner = "InitialBanner";
        public static readonly string RefreshBanner = "RefreshBanner";
    }
}
