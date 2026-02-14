using System;
using System.Threading.Tasks;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class VersionRepository : IVersionRepository
    {
        public VersionInfo versionInfo { get; set; }
        public VersionRepository()
        {
        }
    }
}
