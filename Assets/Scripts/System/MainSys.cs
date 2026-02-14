using UnityEngine;

using XPlan;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class MainSys : SystemBase
    {
        [SerializeField] private ChatModelList models;

        protected override void OnPreInitial()
        {
            if (!ServiceLocator.HasService<IUserRepository>())
            {
                ServiceLocator.RegisterSingleton<IUserRepository>(() => new UserRepository());
            }

            if (!ServiceLocator.HasService<IAuthRepository>())
            {
                ServiceLocator.RegisterSingleton<IAuthRepository>(() => new AuthRepository());
            }

            if (!ServiceLocator.HasService<IChatRoleRepository>())
            {
                ServiceLocator.RegisterSingleton<IChatRoleRepository>(() => new ChatRoleRepository());
            }

            if (!ServiceLocator.HasService<IBannerRepository>())
            {
                ServiceLocator.RegisterSingleton<IBannerRepository>(() => new BannerRepository());
            }

            if (!ServiceLocator.HasService<IModelRepository>())
            {
                ServiceLocator.RegisterSingleton<IModelRepository>(() => new ModelRepository(models));
            }

            if (!ServiceLocator.HasService<IVersionRepository>())
            {
                ServiceLocator.RegisterSingleton<IVersionRepository>(() => new VersionRepository());
            }
        }

        protected override void OnInitialLogic()
        {
            // 註冊 使用者動作監聽
            RegisterLogic(new TrackerBootstrap());

            RegisterLogic(new UserAuthorizationUseCase());

            RegisterLogic(new BlockViewModel());
            RegisterLogic(new OptionViewModel());
        }
    }
}
