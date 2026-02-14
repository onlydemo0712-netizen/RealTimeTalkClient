using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class ChangeBlockStateMsg : MessageBase
    {
        public bool bBlockstate = false;
        public ChangeBlockStateMsg(bool bBlockstate)
        {
            this.bBlockstate = bBlockstate;
        }
    }
}
