using XPlan;

namespace Granden.ElderCareAI
{
    public class LobbySystem : SystemBase
    {
        protected override void OnInitialLogic()
        {
            // Model
            RegisterLogic(new ClearUserDataUseCase());

            // ViewModel
            RegisterLogic(new LobbyViewModel());
        }
    }
}