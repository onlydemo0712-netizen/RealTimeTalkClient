using XPlan;

namespace Granden.ElderCareAI
{
    public class InfoGuideSys : SystemBase
    {
        protected override void OnInitialLogic()
        {
            RegisterLogic(new RequestGuideUseCase());
            RegisterLogic(new KnowledgeGuideViewModel());            
        }
    }
}