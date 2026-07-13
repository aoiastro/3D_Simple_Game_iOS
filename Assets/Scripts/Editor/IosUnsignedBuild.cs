using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace SimpleGame.Editor
{
    public static class IosUnsignedBuild
    {
        public static void Build()
        {
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.example.3dsimplegame");
            PlayerSettings.iOS.appleEnableAutomaticSigning = false;
            PlayerSettings.iOS.appleDeveloperTeamID = string.Empty;
            PlayerSettings.iOS.targetOSVersionString = "15.0";

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true)
            };

            var outputPath = Environment.GetEnvironmentVariable("BUILD_PATH");
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                outputPath = "Build/iOS";
            }

            Directory.CreateDirectory(outputPath);
            var report = BuildPipeline.BuildPlayer(EditorBuildSettings.scenes, outputPath, BuildTarget.iOS, BuildOptions.None);

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"iOS build failed: {report.summary.result}");
            }
        }
    }
}
