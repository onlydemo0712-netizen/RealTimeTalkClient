using UnityEngine;

using XPlan;

namespace Granden.ElderCareAI
{
    public class PushNotificationSys : SystemBase
    {
        [SerializeField] private string pushNotificationAPPID = string.Empty;

        protected override void OnInitialLogic()
        {
            RegisterLogic(new OneSignalPushNotification(pushNotificationAPPID));
        }
    }
}
