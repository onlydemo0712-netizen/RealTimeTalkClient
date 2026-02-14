using System;
using UnityEngine;

using XPlan.BuildTools.Editors;
using XPlan.Net;

namespace Granden.ElderCareAI
{ 
    [CreateAssetMenu(fileName = "Play Config", menuName = "Scriptable Objects/Play Config")]
    public class ElderAIPlayConfig : PlayConfig
    {
        public string websocketUrl;
        public string apiUrl;
        public WebRequestMode mode;
        public bool bEnableDebugMode;
        public string versionInfo;

        public override string ExportRuntimeJson()
        {
            var dto = new RuntimePlayConfigDTO
            {
                websocketUrl        = websocketUrl,
                apiUrl              = apiUrl,
                mode                = mode.ToString(),
                bEnableDebugMode    = bEnableDebugMode,
                verionInfo          = string.IsNullOrEmpty(versionInfo) ? configId : versionInfo
            };

            return JsonUtility.ToJson(dto, prettyPrint: true);
        }
    }
}
