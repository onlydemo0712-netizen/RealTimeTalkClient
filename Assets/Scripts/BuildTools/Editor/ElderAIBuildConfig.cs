using System;
using UnityEditor;
using UnityEngine;

using XPlan.BuildTools.Editors;
using XPlan.Net;

namespace Granden.ElderCareAI
{ 
    [CreateAssetMenu(fileName = "Build Config", menuName = "Scriptable Objects/Build Config")]
    public class ElderAIBuildConfig : BuildConfig
    {
        protected override string GetBuildPath()
        {
            return "Builds/ElderCareAI.apk";
        }

        protected override BuildTarget GetBuildTarget()
        {
            return BuildTarget.Android;
        }
    }
}
