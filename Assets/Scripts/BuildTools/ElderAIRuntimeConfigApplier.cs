using System;
using UnityEngine;
using XPlan.BuildTools.Runtime;
using XPlan.DebugMode;
using XPlan.Net;
using XPlan.Utility;

namespace Granden.ElderCareAI
{
    // -------------------------
    // Runtime DTO（純資料）
    // -------------------------
    [Serializable]
    public class RuntimePlayConfigDTO
    {
        public string websocketUrl;
        public string apiUrl;
        public string mode;
        public bool bEnableDebugMode;
        public string verionInfo;
    }

    public class ElderAIRuntimeConfigApplier : IRuntimeConfigApplier
    {
        public void Apply(string configText)
        {
            if (!ServiceLocator.HasService<IVersionRepository>())
            {
                ServiceLocator.RegisterSingleton<IVersionRepository>(() => new VersionRepository());
            }

            RuntimePlayConfigDTO dto = JsonUtility.FromJson<RuntimePlayConfigDTO>(configText);

            // 設定Websocket Url
            NetConfig.WebsocketUrl  = dto.websocketUrl;
            // 設定API Url
            NetConfig.ApiUrl        = dto.apiUrl;       
            // 設定Debug Mode
            DebugManager.Instance.gameObject.SetActive(dto.bEnableDebugMode);
            // 設定版本資訊
            ServiceLocator.GetService<IVersionRepository>().versionInfo = new VersionInfo(dto.verionInfo);
            // 設定網路模式
            if (Enum.TryParse<WebRequestMode>(dto.mode, ignoreCase: true, out var mode))
            {
                if(mode == WebRequestMode.Offline)
                {
                    // 設定 Mock Api response
                    ApiResponseStub.Init();
                    WebRequestConfig.OfflinePolicy = new OfflineWebRequestPolicy(ApiResponseStub.GetWebResponseData);
                }

                WebRequestConfig.Mode = mode;
            }
        }

        public int Order { get; } = 0;
    }
}
