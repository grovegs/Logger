using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace GroveGames.Logger.Unity.Editor
{
    internal static class LoggerSettingsProvider
    {
        [SettingsProvider]
        public static SettingsProvider CreateProvider()
        {
            return new SettingsProvider("Project/GroveGames/Logger", SettingsScope.Project)
            {
                label = "Logger",
                activateHandler = (searchContext, rootElement) =>
                {
                    var settings = LoggerSettingsAsset.GetOrCreate();

                    var container = new VisualElement
                    {
                        style =
                        {
                            paddingLeft = 10,
                            paddingRight = 10,
                            paddingTop = 10,
                            paddingBottom = 10
                        }
                    };

                    container.Add(CreateHeading("Logger Settings", 19));

                    var assetField = new ObjectField("Settings Asset")
                    {
                        objectType = typeof(UnityLoggerSettings),
                        value = settings,
                        style = { marginBottom = 10 }
                    };
                    assetField.SetEnabled(false);
                    container.Add(assetField);

                    container.Add(CreateFields(settings));
                    container.Add(new HelpBox("Console Enabled applies to AddLogger() without arguments: it adds the console log processor.", HelpBoxMessageType.Info));

                    var heading = CreateHeading("Build Profile Overrides", 14);
                    heading.style.marginTop = 16;
                    container.Add(heading);
                    container.Add(new HelpBox("A build made with a profile uses that profile's override in place of the settings above. The editor uses the active profile's override.", HelpBoxMessageType.Info));

                    var overrides = new VisualElement();
                    container.Add(overrides);
                    RefreshOverrides(overrides);

                    rootElement.Add(container);
                },
                keywords = new HashSet<string>(new[] { "Logger", "Log", "Level", "File", "Buffer", "Channel", "Console", "Build Profile", "Override", "Grove Games" })
            };
        }

        private static Label CreateHeading(string text, int fontSize)
        {
            return new Label(text)
            {
                style =
                {
                    fontSize = fontSize,
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 10
                }
            };
        }

        private static VisualElement CreateFields(UnityLoggerSettings settings)
        {
            var serializedObject = new SerializedObject(settings);
            var fields = new VisualElement();
            fields.Add(new PropertyField(serializedObject.FindProperty("_minLogLevel"), "Min Log Level"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_isConsoleEnabled"), "Console Enabled"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_maxFileCount"), "Max File Count"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_fileFolderName"), "File Folder Name"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_fileBufferSize"), "File Buffer Size"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_fileChannelCapacity"), "File Channel Capacity"));
            fields.Add(new PropertyField(serializedObject.FindProperty("_historyCapacity"), "History Capacity"));
            fields.Bind(serializedObject);
            return fields;
        }

        private static void RefreshOverrides(VisualElement overrides)
        {
            overrides.Clear();
            var guids = AssetDatabase.FindAssets("t:" + nameof(BuildProfile));

            if (guids.Length == 0)
            {
                overrides.Add(new HelpBox("This project has no build profiles.", HelpBoxMessageType.None));
                return;
            }

            var active = BuildProfile.GetActiveBuildProfile();

            foreach (var guid in guids)
            {
                var profile = AssetDatabase.LoadAssetAtPath<BuildProfile>(AssetDatabase.GUIDToAssetPath(guid));

                if (profile == null)
                {
                    continue;
                }

                var foldout = new Foldout
                {
                    text = profile == active ? profile.name + " (active)" : profile.name,
                    value = true,
                    style = { marginBottom = 6 }
                };
                var profileSettings = LoggerSettingsAsset.GetOverride(profile);

                if (profileSettings == null)
                {
                    foldout.Add(new Button(() =>
                    {
                        LoggerSettingsAsset.AddOverride(profile);
                        RefreshOverrides(overrides);
                    })
                    {
                        text = "Add Override",
                        style = { alignSelf = Align.FlexStart }
                    });
                }
                else
                {
                    foldout.Add(CreateFields(profileSettings));
                    foldout.Add(new Button(() =>
                    {
                        LoggerSettingsAsset.RemoveOverride(profile);
                        RefreshOverrides(overrides);
                    })
                    {
                        text = "Remove Override",
                        style = { alignSelf = Align.FlexStart }
                    });
                }

                overrides.Add(foldout);
            }
        }
    }
}
