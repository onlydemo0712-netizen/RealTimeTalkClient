using System;
using System.Collections.Generic;

using XPlan;
using XPlan.Activity;
using XPlan.UI;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    public class UserAuthorizationUseCase: LogicComponent
    {
        public UserAuthorizationUseCase()
        {
            UserAuthorizationUtility.RequestAuthorization(DevicePermission.Microphone, (bResult) => 
            {
                if (bResult)
                    return;

                new ShowDialogue(DialogType.SingleButton, "Key_NoMicrophone");
            });
        }
    }
}