using GarageBook.Core.Models;

namespace GarageBook.Core.Storage;

/// <summary>
/// Saves the data in one JSON file. A save goes to a temporary file first, and the previous
/// version stays as ".bak". A crash in the middle of a save cannot destroy the data.
/// </summary>
public class JsonDataStore : IDataStore
{
    private readonly string _path;
    private string BackupPath => _path + ".bak";
    private string TempPath => _path + ".tmp";

    public JsonDataStore(string path)
    {
        _path = path;
    }

    public async Task<LoadResult> LoadAsync()
    {
        bool mainExists = File.Exists(_path);
        if (mainExists)
        {
            try
            {
                return new LoadResult(await ReadAsync(_path).ConfigureAwait(false));
            }
            catch (RuleException)
            {
                // Keep the damaged file, so nothing is lost for good.
                File.Move(_path, $"{_path}.damaged-{DateTime.Now:yyyyMMdd-HHmmssfff}");
            }
        }

        if (File.Exists(BackupPath))
        {
            try
            {
                var data = await ReadAsync(BackupPath).ConfigureAwait(false);
                return new LoadResult(data, "The data file was damaged or missing. The previous saved version was loaded.");
            }
            catch (RuleException)
            {
                mainExists = true;
            }
        }

        return new LoadResult(new WorkshopData(), mainExists
            ? "The data file was damaged and could not be read. A copy was kept next to it, and the program starts empty."
            : null);
    }

    public async Task SaveAsync(WorkshopData data)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(_path));
        Directory.CreateDirectory(folder!);

        using (var writer = new StreamWriter(TempPath, false))
        {
            await writer.WriteAsync(WorkshopJson.ToJson(data)).ConfigureAwait(false);
        }

        if (File.Exists(_path))
            File.Replace(TempPath, _path, BackupPath);
        else
            File.Move(TempPath, _path);
    }

    private static async Task<WorkshopData> ReadAsync(string path)
    {
        using var reader = new StreamReader(path);
        return WorkshopJson.FromJson(await reader.ReadToEndAsync().ConfigureAwait(false));
    }
}
