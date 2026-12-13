using NUnit.Framework;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEngine;

namespace GroveGames.Logger.Unity.Editor.Tests
{
    public sealed class LoggerSettingsAssetTests
    {
        private BuildProfile _profile = null!;

        [SetUp]
        public void SetUp()
        {
            _profile = BuildProfile.CreateBuildProfile(BuildProfile.GetInstalledPlatformModules()[0].platformGuid, "LoggerSettingsAssetTests", null);
        }

        [TearDown]
        public void TearDown()
        {
            AssetDatabase.DeleteAsset(AssetDatabase.GetAssetPath(_profile));
            LoggerSettingsAsset.GetOrCreate();
        }

        [Test]
        public void GetOrCreate_SettingsAsset_IsReturnedAtRuntime()
        {
            var asset = LoggerSettingsAsset.GetOrCreate();

            var settings = UnityLoggerSettings.GetOrCreate();

            Assert.AreSame(asset, settings);
        }

        [Test]
        public void GetOrCreate_SettingsAsset_IsPreloaded()
        {
            var asset = LoggerSettingsAsset.GetOrCreate();

            var preloaded = PlayerSettings.GetPreloadedAssets();

            Assert.Contains(asset, preloaded);
        }

        [Test]
        public void IsConsoleEnabled_NewSettings_IsTrue()
        {
            var settings = ScriptableObject.CreateInstance<UnityLoggerSettings>();

            Assert.IsTrue(settings.IsConsoleEnabled);

            Object.DestroyImmediate(settings);
        }

        [Test]
        public void GetOverride_NewProfile_ReturnsNull()
        {
            Assert.IsTrue(LoggerSettingsAsset.GetOverride(_profile) == null);
        }

        [Test]
        public void AddOverride_Profile_StoresACopyOfTheSettingsInTheProfile()
        {
            var settings = LoggerSettingsAsset.GetOrCreate();

            var profileSettings = LoggerSettingsAsset.AddOverride(_profile);

            Assert.AreNotSame(settings, profileSettings);
            Assert.AreSame(profileSettings, LoggerSettingsAsset.GetOverride(_profile));
            Assert.AreEqual(settings.MinLogLevel, profileSettings.MinLogLevel);
            Assert.AreEqual(settings.IsConsoleEnabled, profileSettings.IsConsoleEnabled);
            Assert.AreEqual(AssetDatabase.GetAssetPath(_profile), AssetDatabase.GetAssetPath(profileSettings));
        }

        [Test]
        public void RemoveOverride_ProfileWithOverride_LeavesNone()
        {
            LoggerSettingsAsset.AddOverride(_profile);

            LoggerSettingsAsset.RemoveOverride(_profile);

            Assert.IsTrue(LoggerSettingsAsset.GetOverride(_profile) == null);
        }

        [Test]
        public void Preload_Override_ReplacesTheSettingsUntilGetOrCreate()
        {
            var settings = LoggerSettingsAsset.GetOrCreate();
            var profileSettings = LoggerSettingsAsset.AddOverride(_profile);

            LoggerSettingsAsset.Preload(profileSettings);
            var duringBuild = FindPreloaded();
            LoggerSettingsAsset.GetOrCreate();
            var afterBuild = FindPreloaded();

            Assert.AreSame(profileSettings, duringBuild);
            Assert.AreSame(settings, afterBuild);
        }

        private static UnityLoggerSettings? FindPreloaded()
        {
            UnityLoggerSettings? found = null;
            var count = 0;

            foreach (var asset in PlayerSettings.GetPreloadedAssets())
            {
                if (asset is UnityLoggerSettings settings)
                {
                    found = settings;
                    count++;
                }
            }

            Assert.AreEqual(1, count);
            return found;
        }
    }
}
