namespace Granden.ElderCareAI
{    
    public class LoginRequest
    {
        public string account;
        public string password;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Token { get; set; }

        public LoginResponse(string accessToken, bool bSuccess) 
        { 
            this.Token      = accessToken;
            this.Success    = bSuccess;
        }
    }
}
