using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VerdantHollow.EditorTools
{
    /// <summary>
    /// One-click standalone builds. The game is procedural, so a build only needs the
    /// bootstrap scene; everything else is generated at runtime.
    ///
    /// Command line (CI or batch mode):
    ///   Unity -batchmode -quit -projectPath . -executeMethod VerdantHollow.EditorTools.BuildScript.BuildWindowsCI
    /// </summary>
    public static class BuildScript
    {
        const string ScenePath = "Assets/Scenes/VerdantHollow.unity";
        const string WindowsPath = "Builds/Windows/VerdantHollow.exe";
        const string LinuxPath = "Builds/Linux/VerdantHollow.x86_64";
        const string MacPath = "Builds/Mac/VerdantHollow.app";

        // game-ci uploads the contents of build/, so CI builds land there.
        const string CiRoot = "build";

        [MenuItem("Verdant Hollow/Build Windows (x64)", false, 20)]
        public static void BuildWindows() { Build(BuildTarget.StandaloneWindows64, WindowsPath); }

        [MenuItem("Verdant Hollow/Build Linux (x64)", false, 21)]
        public static void BuildLinux() { Build(BuildTarget.StandaloneLinux64, LinuxPath); }

        [MenuItem("Verdant Hollow/Build macOS", false, 22)]
        public static void BuildMac() { Build(BuildTarget.StandaloneOSX, MacPath); }

        // Entry points for -executeMethod in batch mode.
        public static void BuildWindowsCI() { Build(BuildTarget.StandaloneWindows64, CiRoot + "/Windows/VerdantHollow.exe"); }
        public static void BuildLinuxCI() { Build(BuildTarget.StandaloneLinux64, CiRoot + "/Linux/VerdantHollow.x86_64"); }

        static void Build(BuildTarget target, string location)
        {
            if (!File.Exists(ScenePath)) VerdantTools.CreatePlayableScene();

            string dir = Path.GetDirectoryName(location);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = location,
                target = target,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
                Debug.Log("[Verdant Hollow] Built " + location + " (" + (summary.totalSize / (1024 * 1024)) + " MB)");
            else
                throw new System.Exception("[Verdant Hollow] Build failed: " + summary.result + " with " + summary.totalErrors + " errors");
        }
    }
}
