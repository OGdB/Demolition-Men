using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// The browser build for oeds.space/play/demolition-men: Tools ▸ Demolition ▸ Build ▸ WebGL for
/// oeds.space, or batch <c>-buildTarget WebGL -executeMethod WebBuild.BuildCli -quit</c>.
/// It makes <c>Builds/WebGL/</c> (the same build the itch.io upload sends) unless that build was
/// made from exactly what is in the project now, and gives every new build a cache-busting
/// version in <c>Builds/WebGL.version</c>. <c>tools/web/deploy.sh</c> sends it to the VPS.
/// </summary>
public static class WebBuild
{
    [MenuItem("Tools/Demolition/Build/WebGL for oeds.space")]
    private static void BuildMenu() => BuildIfChanged();

    /// <summary>Batch mode: exits 1 when the build fails.</summary>
    public static void BuildCli()
    {
        if (!BuildIfChanged())
            EditorApplication.Exit(1);
    }

    private static bool BuildIfChanged()
    {
        bool current = ItchUpload.BuildIsCurrent() && File.Exists(ItchUpload.VersionPath);
        if (!current && !ItchUpload.Build())
            return false;
        string version = File.ReadAllText(ItchUpload.VersionPath).Trim();
        Debug.Log($"WebGL build v={version}{(current ? ", unchanged since it was made" : "")}. "
            + "To put it live: tools/web/deploy.sh <ssh-target> (tools/web/README.md)");
        return true;
    }
}
