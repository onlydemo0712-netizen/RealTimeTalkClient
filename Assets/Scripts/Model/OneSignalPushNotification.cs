using System;
using System.Collections;

using UnityEngine;
using XPlan;
using OneSignalSDK;

namespace Granden.ElderCareAI
{
    public class OneSignalPushNotification : LogicComponent
    {
        private const float CanRequestTimeout = 5f;

        public OneSignalPushNotification(string appId)
        {
            OneSignal.Initialize(appId);

            StartCoroutine(RequestPermissionNextFrame());
        }

        private IEnumerator RequestPermissionNextFrame()
        {            
            Debug.Log("[OneSignal] CanRequestPermission: " + OneSignal.Notifications.CanRequestPermission);

            // 等 OneSignal 初始化好、CanRequestPermission 變成 true
            float elapsed = 0f;
            while (!OneSignal.Notifications.CanRequestPermission && elapsed < CanRequestTimeout)
            {
                elapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            if (!OneSignal.Notifications.CanRequestPermission)
            {
                Debug.LogWarning(
                    $"[OneSignal] 等待 CanRequestPermission 超時（{CanRequestTimeout} 秒），不再繼續等待。"
                );
                yield break;
            }

            var task = OneSignal.Notifications.RequestPermissionAsync(true);
            
            while (!task.IsCompleted)
            {
                yield return null;
            }

            bool result = task.Result;
            Debug.Log("Permission:" + result);

            yield return null;
        }
    }
}