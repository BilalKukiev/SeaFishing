using System;
using System.IO;
using System.IO.Compression;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SeaFishing
{
    public static class MyIndieBuild
    {
        [MenuItem("Sea Fishing/Build MyIndie ZIP")]
        public static void Build()
        {
            const BuildTarget target = BuildTarget.WebGL;
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, target))
                throw new BuildFailedException("Установите Web Build Support через Unity Hub.");
            if (EditorUserBuildSettings.activeBuildTarget != target)
                throw new BuildFailedException("Выберите File → Build Profiles → Web → Switch Platform и повторите сборку.");

            string root = Path.GetFullPath("Builds/MyIndie");
            string output = Path.Combine(root, Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(output);
            string archive = Path.Combine(root, "SeaFishing.zip");
            var compression = PlayerSettings.WebGL.compressionFormat;
            var template = PlayerSettings.WebGL.template;
            try
            {
                PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
                PlayerSettings.WebGL.template = "PROJECT:MyIndie";
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/SeaFishing/Scenes/SeaFishingCanvas.unity" },
                    locationPathName = output,
                    target = target,
                    options = BuildOptions.None
                });
                if (report == null || report.summary.result != BuildResult.Succeeded)
                    throw new BuildFailedException("Ошибка сборки Web. Проверьте Console.");
            }
            finally
            {
                PlayerSettings.WebGL.template = template;
                PlayerSettings.WebGL.compressionFormat = compression;
            }

            string index = File.ReadAllText(Path.Combine(output, "index.html"));
            if (!index.Contains("autoSyncPersistentDataPath") || index.Contains("{{{"))
                throw new BuildFailedException("Ошибка обработки шаблона MyIndie.");
            string temporary = output + ".zip";
            using (var zip = ZipFile.Open(temporary, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(Path.Combine(output, "index.html"), "index.html");
                const string licenses = "Assets/SeaFishing/ThirdParty/Licenses";
                foreach (var family in new[] { "GolosText", "Lora", "NotoSans" })
                {
                    string name = family + "-OFL.txt";
                    string source = Path.Combine(licenses, name);
                    if (!File.Exists(source) || new FileInfo(source).Length == 0)
                        throw new BuildFailedException($"Отсутствует лицензия шрифта {source}.");
                    zip.CreateEntryFromFile(source, "ThirdParty/Licenses/" + name);
                }
                foreach (string folder in new[] { "Build", "StreamingAssets" })
                {
                    string path = Path.Combine(output, folder);
                    if (!Directory.Exists(path)) continue;
                    foreach (string file in Directory.GetFiles(path, "*", SearchOption.AllDirectories))
                        zip.CreateEntryFromFile(file, file.Substring(output.Length + 1).Replace('\\', '/'));
                }
            }
            using (var zip = ZipFile.OpenRead(temporary))
            {
                if (new FileInfo(temporary).Length >= 2000000000L)
                    throw new BuildFailedException("Размер ZIP превышает лимит MyIndie.");
                foreach (string suffix in new[] { ".loader.js", ".framework.js", ".data", ".wasm" })
                {
                    bool found = false;
                    foreach (var entry in zip.Entries)
                        if (entry.Length > 0 && entry.FullName.EndsWith(suffix, StringComparison.Ordinal)
                            && index.Contains(entry.FullName))
                            found = true;
                    if (!found) throw new BuildFailedException("Не найден файл сборки " + suffix);
                }
            }
            File.Copy(temporary, archive, true);
            File.Delete(temporary);
            Debug.Log("Готово: " + archive);
            if (!Application.isBatchMode) EditorUtility.RevealInFinder(archive);
        }
    }
}
