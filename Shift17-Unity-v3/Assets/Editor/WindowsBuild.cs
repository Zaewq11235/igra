using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Echo17
{
    public static class WindowsBuild
    {
        [MenuItem("Shift 17/Build Windows x64")]
        public static void Build()
        {
            Directory.CreateDirectory("Build/Windows");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/Institute.unity" },
                locationPathName = "Build/Windows/Shift17.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            var report = BuildPipeline.BuildPlayer(options);
            if(report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed. See the Editor log.");
            File.Copy("FONTS.txt","Build/Windows/FONTS.txt",true);
            File.Copy("SOURCES.txt","Build/Windows/SOURCES.txt",true);
        }
    }
}
