using System;
using System.Threading.Tasks;

namespace Granden.ElderCareAI
{   
    public class VersionInfo
    {
        public string Version { get; set; }
        //public DateTime ReleaseDate { get; set; }
        //public string ChangeLog { get; set; }

        public VersionInfo(string version)
        {
            Version = version;
        }
    }

    public interface IVersionRepository
    {
        VersionInfo versionInfo { get; set; }
    }
}
