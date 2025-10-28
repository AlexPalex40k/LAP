using System.Text.Json;

namespace LAP.Builder;

public static class LightBuilder
{
    public static int Main()
    {
        try
        {
            var solutionFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\");
            var projectDirectory = Path.Combine(solutionFolder, "net8.0-windows");

            var jsonPath = Path.Combine(projectDirectory, "appsettings.json");
            if (!File.Exists(jsonPath))
            {
                Console.WriteLine("appsettings.json пустой или не найден.");
                return -1;
            }

            var json = File.ReadAllText(jsonPath);
            if (string.IsNullOrWhiteSpace(json))
            {
                Console.WriteLine("appsettings.json пустой или не найден.");
                return -1;
            }

            var settings = JsonDocument.Parse(json);
            var enabledModules = settings.RootElement.GetProperty("EnabledModules")
                .EnumerateArray()
                .Select(e => e.GetString())
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .ToList();

            // Создаём отдельную папку со включёнными модулями: копируем всё и удаляем лишнее
            var selectedDirectory = Path.Combine(solutionFolder, "LAP.release");
            if (Directory.Exists(selectedDirectory))
            {
                Directory.Delete(selectedDirectory, recursive: true);
            }
            CopyDirectory(projectDirectory, selectedDirectory);

            DeleteUnusedDll(selectedDirectory, enabledModules);
            DeleteUnusedPdbs(selectedDirectory, enabledModules);
            DeleteUnusedDepsFiles(selectedDirectory, enabledModules);

            Console.WriteLine($"Проект отсортирован. Директория: {selectedDirectory}");
            return 0;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return -1;
        }
    }

    private static void DeleteUnusedPdbs(string projectDirectory, List<string?> enabledModules)
    {
        var pdbs = Directory.GetFiles(projectDirectory, "LAP.*.pdb");
        var allowedPdbs = enabledModules.Select(m => $"LAP.{m}.pdb").ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var path in pdbs)
        {
            var dllName = Path.GetFileName(path);
            if (!allowedPdbs.Contains(dllName))
            {
                File.Delete(path);
            }
        }
    }

    private static void DeleteUnusedDll(string projectDirectory, List<string?> enabledModules)
    {
        var allLisDlls = Directory.GetFiles(projectDirectory, "LAP.*.dll");
        var allowedDlls = enabledModules.Select(m => $"LAP.{m}.dll").ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var dllPath in allLisDlls)
        {
            var dllName = Path.GetFileName(dllPath);
            if (!allowedDlls.Contains(dllName))
            {
                File.Delete(dllPath);
            }
        }
    }

    private static void DeleteUnusedDepsFiles(string projectDirectory, List<string?> enabledModules)
    {
        var deps = Directory.GetFiles(projectDirectory, "LAP.*.deps.json");
        var allowedDeps = enabledModules.Select(m => $"LAP.{m}.deps.json").ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var path in deps)
        {
            var dllName = Path.GetFileName(path);
            if (!allowedDeps.Contains(dllName))
            {
                File.Delete(path);
            }
        }
    }

    private static void CopyDirectory(string sourceDir, string destDir)
    {
        Directory.CreateDirectory(destDir);

        foreach (var file in Directory.GetFiles(sourceDir))
        {
            var destFile = Path.Combine(destDir, Path.GetFileName(file));
            File.Copy(file, destFile, overwrite: true);
        }

        foreach (var directory in Directory.GetDirectories(sourceDir))
        {
            var dirName = Path.GetFileName(directory);
            var destSub = Path.Combine(destDir, dirName);
            CopyDirectory(directory, destSub);
        }
    }
}
