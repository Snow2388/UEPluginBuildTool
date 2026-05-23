using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace UEPluginBuildTool;

public class EngineInfo
{
    public string DisplayName { get; set; } = "";
    public string Version { get; set; } = "";
    public string InstallDir { get; set; } = "";
    public string RunUatPath { get; set; } = "";

    public override string ToString() => DisplayName;
}

public static class EngineDetector
{
    /// <summary>
    /// Detect installed Unreal Engine versions. Uses the Epic Games Launcher's
    /// registry entries as the primary source, then falls back to scanning
    /// known install directories.
    /// </summary>
    public static List<EngineInfo> DetectEngines()
    {
        var engines = DetectFromRegistry();
        if (engines.Count > 0)
            return engines.OrderByDescending(e => e.Version).ToList();

        return ScanDirectories();
    }

    private static List<EngineInfo> DetectFromRegistry()
    {
        var engines = new List<EngineInfo>();

        // HKCU — custom / source-built engines
        TryReadRegistry(Registry.CurrentUser,
            @"SOFTWARE\Epic Games\Unreal Engine\Builds",
            (version, path) => engines.Add(CreateEngine(version, path)));

        // HKLM — launcher-installed release engines
        TryReadSubkeyRegistry(Registry.LocalMachine,
            @"SOFTWARE\EpicGames\Unreal Engine",
            (version, path) => engines.Add(CreateEngine(version, path)));

        return engines;
    }

    private static void TryReadRegistry(
        RegistryKey baseKey, string subKey,
        Action<string, string> onFound)
    {
        try
        {
            using var key = baseKey.OpenSubKey(subKey);
            if (key == null) return;

            foreach (var valueName in key.GetValueNames())
            {
                var installDir = key.GetValue(valueName) as string;
                if (!string.IsNullOrEmpty(installDir) && File.Exists(
                    Path.Combine(installDir, "Engine", "Build", "BatchFiles", "RunUAT.bat")))
                    onFound(valueName, installDir);
            }
        }
        catch { }
    }

    private static void TryReadSubkeyRegistry(
        RegistryKey baseKey, string subKey,
        Action<string, string> onFound)
    {
        try
        {
            using var key = baseKey.OpenSubKey(subKey);
            if (key == null) return;

            foreach (var versionName in key.GetSubKeyNames())
            {
                using var versionKey = key.OpenSubKey(versionName);
                if (versionKey == null) continue;

                var installDir = versionKey.GetValue("InstalledDirectory") as string;
                if (!string.IsNullOrEmpty(installDir) && File.Exists(
                    Path.Combine(installDir, "Engine", "Build", "BatchFiles", "RunUAT.bat")))
                    onFound(versionName, installDir);
            }
        }
        catch { }
    }

    private static EngineInfo CreateEngine(string version, string installDir)
    {
        var runUat = Path.Combine(
            installDir, "Engine", "Build", "BatchFiles", "RunUAT.bat");

        return new EngineInfo
        {
            DisplayName = $"Unreal Engine {version} ({installDir})",
            Version = version,
            InstallDir = installDir,
            RunUatPath = runUat
        };
    }

    private static readonly string[] FallbackRoots =
    [
        @"C:\Program Files\Epic Games"
    ];

    private static List<EngineInfo> ScanDirectories()
    {
        var engines = new List<EngineInfo>();

        foreach (var root in FallbackRoots)
        {
            if (!Directory.Exists(root))
                continue;

            foreach (var dir in Directory.GetDirectories(root, "UE_*"))
            {
                var dirName = Path.GetFileName(dir);
                var version = dirName.Length > 3 ? dirName[3..] : "";
                var runUat = Path.Combine(
                    dir, "Engine", "Build", "BatchFiles", "RunUAT.bat");

                if (!File.Exists(runUat))
                    continue;

                engines.Add(new EngineInfo
                {
                    DisplayName = $"Unreal Engine {version} ({dir})",
                    Version = version,
                    InstallDir = dir,
                    RunUatPath = runUat
                });
            }
        }

        return engines;
    }
}
