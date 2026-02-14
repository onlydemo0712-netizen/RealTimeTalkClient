using System;
using System.Threading.Tasks;

namespace Granden.ElderCareAI
{
    public interface IAuthRepository
    {
        string AccessToken { get; set; }
        Task<LoginResult> Login(string account);
        void Clear();
    }
}
