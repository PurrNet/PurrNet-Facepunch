using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;

// Checks the import settings of the bundled managed Facepunch.Steamworks DLLs. The editor only compiles against the
// copies whose Editor settings match its own OS, so an OS with no copy fails with "type not found" errors and an OS
// with two copies fails with duplicate types. The CI editor runs on Linux, but each editor only sees its own OS,
// so this reads the settings instead of relying on what compiled.
public class FacepunchPluginSettingsTests
{
    const string PluginsPath = "Packages/dev.purrnet.facepunch/Plugins";

    static List<PluginImporter> ManagedFacepunchPlugins()
    {
        var importers = PluginImporter.GetAllImporters()
            .Where(i => i.assetPath.StartsWith(PluginsPath + "/") && !i.isNativePlugin)
            .Where(i => System.IO.Path.GetFileName(i.assetPath).StartsWith("Facepunch.Steamworks."))
            .ToList();
        Assert.That(importers, Is.Not.Empty, $"No managed Facepunch.Steamworks DLL found under {PluginsPath}");
        return importers;
    }

    // The editor is 64-bit only, so x86 copies never load in it.
    static bool LoadsInEditor(PluginImporter importer, string os)
    {
        if (!importer.GetCompatibleWithEditor())
            return false;
        string editorOS = importer.GetEditorData("OS");
        string cpu = importer.GetEditorData("CPU");
        bool osMatches = string.IsNullOrEmpty(editorOS) || editorOS == "AnyOS" || editorOS == os;
        bool cpuMatches = string.IsNullOrEmpty(cpu) || cpu == "AnyCPU" || cpu == "x86_64" || cpu == "ARM64";
        return osMatches && cpuMatches;
    }

    [TestCase("Windows")]
    [TestCase("OSX")]
    [TestCase("Linux")]
    public void ExactlyOneManagedLibraryLoadsInEditor(string os)
    {
        var loaded = ManagedFacepunchPlugins()
            .Where(i => LoadsInEditor(i, os))
            .Select(i => System.IO.Path.GetFileName(i.assetPath))
            .ToList();
        Assert.That(loaded.Count, Is.EqualTo(1),
            $"Managed Facepunch.Steamworks DLLs loaded by a {os} editor: [{string.Join(", ", loaded)}]");
    }

    [TestCase(BuildTarget.StandaloneWindows64)]
    [TestCase(BuildTarget.StandaloneOSX)]
    [TestCase(BuildTarget.StandaloneLinux64)]
    public void ExactlyOneManagedLibraryShipsInPlayer(BuildTarget target)
    {
        var included = ManagedFacepunchPlugins()
            .Where(i => i.GetCompatibleWithPlatform(target))
            .Select(i => System.IO.Path.GetFileName(i.assetPath))
            .ToList();
        Assert.That(included.Count, Is.EqualTo(1),
            $"Managed Facepunch.Steamworks DLLs included in a {target} player: [{string.Join(", ", included)}]");
    }
}
