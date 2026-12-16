using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;

namespace WardLauncher.Services;

/// <summary>
/// Downloads and keeps a private Temurin JRE for WardLauncher.
/// The runtime is stored inside the selected game directory and does not
/// modify the system-wide Java installation.
/// </summary>
public sealed class JavaRuntimeService
{
    private static readonly HttpClient Http = new()
    {
        Timeout = TimeSpan.FromMinutes(15)
    };

    public static int GetRequiredMajor(string minecraftVersion)
    {
        if (minecraftVersion == "release" || string.IsNullOrWhiteSpace(minecraftVersion))
            return 21;

        var parts = minecraftVersion.Split('.');
        if (parts.Length >= 2 &&
            int.TryParse(parts[1], out var minor))
        {
            if (minor >= 20)
            {
                if (minor > 20) return 21;
                if (parts.Length >= 3 && int.TryParse(parts[2], out var patch))
                    return patch >= 5 ? 21 : 17;
                return 17;
            }

            if (minor >= 18) return 17;
        }

        // Older Minecraft releases generally use Java 8.
        return 8;
    }

    public async Task<string> EnsureRuntimeAsync(
        string gameDirectory,
        int majorVersion,
        IProgress<string>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (majorVersion is not (8 or 17 or 21))
            throw new ArgumentOutOfRangeException(nameof(majorVersion), "Supported Java versions: 8, 17, 21.");

        var runtimeRoot = Path.Combine(gameDirectory, "runtimes", $"temurin-{majorVersion}-x64");
        var javaw = Path.Combine(runtimeRoot, "bin", "javaw.exe");
        if (File.Exists(javaw))
        {
            progress?.Report($"Java {majorVersion} уже установлена.");
            return javaw;
        }

        Directory.CreateDirectory(Path.Combine(gameDirectory, "runtimes"));
        var tempRoot = Path.Combine(gameDirectory, "runtimes", $".temurin-{majorVersion}-{Guid.NewGuid():N}");
        var zipPath = tempRoot + ".zip";
        Directory.CreateDirectory(tempRoot);

        try
        {
            // Adoptium API redirects to the official Eclipse Temurin binary.
            var url = $"https://api.adoptium.net/v3/binary/latest/{majorVersion}/ga/windows/x64/jre/hotspot/normal/eclipse";
            progress?.Report($"Скачиваем Eclipse Temurin Java {majorVersion}…");

            using (var response = await Http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken))
            {
                response.EnsureSuccessStatusCode();
                await using var input = await response.Content.ReadAsStreamAsync(cancellationToken);
                await using var output = new FileStream(zipPath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true);
                await input.CopyToAsync(output, cancellationToken);
            }

            progress?.Report("Распаковываем Java…");
            ZipFile.ExtractToDirectory(zipPath, tempRoot, overwriteFiles: true);

            var extractedJava = Directory.GetFiles(tempRoot, "javaw.exe", SearchOption.AllDirectories)
                .FirstOrDefault(path => path.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase));

            if (extractedJava is null)
                throw new InvalidDataException("В архиве Java не найден bin\\javaw.exe.");

            var sourceRoot = Directory.GetParent(Path.GetDirectoryName(extractedJava)!)!.FullName;
            if (Directory.Exists(runtimeRoot))
                Directory.Delete(runtimeRoot, recursive: true);

            Directory.Move(sourceRoot, runtimeRoot);

            if (!File.Exists(javaw))
                throw new InvalidDataException("Java распакована, но javaw.exe не найден.");

            progress?.Report($"Java {majorVersion} готова.");
            return javaw;
        }
        finally
        {
            if (File.Exists(zipPath)) File.Delete(zipPath);
            if (Directory.Exists(tempRoot)) Directory.Delete(tempRoot, recursive: true);
        }
    }

    public async Task<string> GetVersionAsync(string javawPath, CancellationToken cancellationToken = default)
    {
        var start = new ProcessStartInfo
        {
            FileName = javawPath,
            Arguments = "-version",
            UseShellExecute = false,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };

        using var process = Process.Start(start) ?? throw new InvalidOperationException("Не удалось запустить Java.");
        var errorTask = process.StandardError.ReadToEndAsync(cancellationToken);
        var outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        await process.WaitForExitAsync(cancellationToken);
        return (await errorTask) + (await outputTask);
    }
}
