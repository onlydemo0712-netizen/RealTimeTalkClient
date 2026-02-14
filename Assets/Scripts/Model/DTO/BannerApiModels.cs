namespace Granden.ElderCareAI
{
    public class UpdateBannerRequest
    {
    }

    public class UpdateBannerResponse
    {        
        public string Id { get; set; }      = string.Empty;
        public int InfoType { get; set; }       // health or sport
        public int BannerType { get; set; }     // Banner or Image or Text or URL
        public string Title { get; set; }   = string.Empty;
        public string Content { get; set; } = string.Empty;

        public UpdateBannerResponse(string id, int infoType, int bannerType, string title, string content)
        {
            Id          = id;
            InfoType    = infoType;
            BannerType  = bannerType;
            Title       = title;
            Content     = content;
        }   
    }
}
