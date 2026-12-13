using UnityEditor.Build;
using UnityEditor.Build.Profile;
using UnityEditor.Build.Reporting;

namespace GroveGames.Logger.Unity.Editor
{
    internal sealed class LoggerSettingsBuildProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            LoggerSettingsAsset.GetOrCreate();
            var profileSettings = BuildProfile.GetActiveComponent<UnityLoggerSettings>();

            if (profileSettings != null)
            {
                LoggerSettingsAsset.Preload(profileSettings);
            }
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            LoggerSettingsAsset.GetOrCreate();
        }
    }
}
