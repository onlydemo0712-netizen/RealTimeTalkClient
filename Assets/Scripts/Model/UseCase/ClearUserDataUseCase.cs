using XPlan;

namespace Granden.ElderCareAI
{
    public class ClearUserDataUseCase : LogicComponent
    {
        [NotifyHandler]
        public void ClearUserData(ClearUserDataMsg msg)
        {
            // 清除 UserData 與 AccessToken
            if(TryGetService<IUserRepository>(out IUserRepository userRepo))
            {
                userRepo.Clear();
            }

            if (TryGetService<IAuthRepository>(out IAuthRepository authRepo))
            {
                authRepo.Clear();
            }
        }
    }
}
