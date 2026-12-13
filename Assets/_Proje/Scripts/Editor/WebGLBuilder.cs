using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Menü: korkuOyn > Tarayıcı sürümü oluştur (itch.io).
/// Oyunu WebGL olarak derler ve itch.io'ya yüklenecek ZIP dosyasını hazırlar:
///   proje klasörü/Builds/Karacam_WebGL.zip
/// </summary>
public static class WebGLBuilder
{
    const string ScenePath = "Assets/_Proje/Scenes/Oyun.unity";
    const string OutDir = "Builds/WebGL";
    const string ZipPath = "Builds/Karacam_WebGL.zip";

    [MenuItem("korkuOyn/Tarayıcı sürümü oluştur (itch.io)")]
    public static void Build()
    {
        if (!File.Exists(ScenePath))
        {
            EditorUtility.DisplayDialog("korkuOyn",
                "Önce sahneyi oluştur:\nkorkuOyn > Oyun sahnesini oluştur (köy)", "Tamam");
            return;
        }
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
        {
            EditorUtility.DisplayDialog("WebGL modülü yüklü değil",
                "Unity Hub'ı aç > Installs > Unity 6.7 sürümünün yanındaki dişli > Add modules >\n" +
                "\"Web Build Support\" (WebGL) işaretle > Install.\n\n" +
                "Kurulum bitince Unity'yi yeniden açıp bu menüyü tekrar seç.", "Tamam");
            return;
        }

        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.WebGL)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);

        // itch.io ile sorunsuz çalışan ayarlar
        PlayerSettings.productName = "Karacam";
        PlayerSettings.companyName = "korkuOyn";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.runInBackground = true;

        if (Directory.Exists(OutDir)) Directory.Delete(OutDir, true);
        Directory.CreateDirectory("Builds");

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutDir,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None,
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorUtility.DisplayDialog("Derleme başarısız",
                "Tarayıcı sürümü oluşturulamadı. Console penceresindeki kırmızı hataları Claude'a gönder.", "Tamam");
            return;
        }

        if (File.Exists(ZipPath)) File.Delete(ZipPath);
        ZipFile.CreateFromDirectory(OutDir, ZipPath, System.IO.Compression.CompressionLevel.Optimal, false);
        long mb = new FileInfo(ZipPath).Length / (1024 * 1024);
        Debug.Log($"korkuOyn: tarayıcı sürümü hazır: {Path.GetFullPath(ZipPath)} ({mb} MB)");
        EditorUtility.RevealInFinder(Path.GetFullPath(ZipPath));
        EditorUtility.DisplayDialog("Hazır!",
            $"Karacam_WebGL.zip oluşturuldu ({mb} MB).\nAçılan klasördeki bu dosyayı itch.io'ya yükle.", "Tamam");
    }
}
