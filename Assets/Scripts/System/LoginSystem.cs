using XPlan;

namespace Granden.ElderCareAI
{
    public class LoginSystem : SystemBase
    {
        protected override void OnInitialLogic()
        {
            RegisterLogic(new AccountLoginUseCase());
            RegisterLogic(new InitRepositoryUseCase());

            RegisterLogic(new LoginViewModel());
        }
    }
}
