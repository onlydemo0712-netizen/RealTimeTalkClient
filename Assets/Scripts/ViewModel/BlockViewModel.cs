using System;
using System.Collections.Generic;
using XPlan;
using XPlan.Interface;
using XPlan.Net;
using XPlan.Observe;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class BlockViewModel : ViewModelBase, ITickable
    {
        private ObservableProperty<bool> blockTrigger   = new (false);
        private bool bBlockstate                        = false;

        public void Tick(float deltaTime)
        {
            bool bBlockTrigger = WebRequestHelper.GetWaitingNum() > 0 || bBlockstate;

            if (blockTrigger.Value != bBlockTrigger)
            {
                blockTrigger.Value = bBlockTrigger;
            }
        }

        [NotifyHandler]
        public void ChangeBlockState(ChangeBlockStateMsg msg)
        {
            bBlockstate = msg.bBlockstate;
        }
    }
}
