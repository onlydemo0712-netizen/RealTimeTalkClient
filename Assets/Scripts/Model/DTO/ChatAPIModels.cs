namespace Granden.ElderCareAI
{
    public class ChatRoleRequest
    {
    }

    public class ChatRoleResponse
    {
        public string RoleId { get; set; }
        public string ModelId { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public bool IsMale { get; set; }
        public bool SpeakFirst { get; set; }
        public string Motion { get; set; }

        public ChatRoleResponse(string roleId, string modelId, string roleName, string description, bool isMale, bool speakFirst)
        {
            RoleId      = roleId;
            ModelId     = modelId;
            RoleName    = roleName;
            Description = description;
            IsMale      = isMale;
            SpeakFirst  = speakFirst;
        }
    }

    public class InitConversationRequest
    {
        public string RoleId { get; set; }
    }

    public class InitConversationResponse
    { }
}
