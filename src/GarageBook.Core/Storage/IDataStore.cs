using GarageBook.Core.Models;

namespace GarageBook.Core.Storage;

public class LoadResult
{
    public WorkshopData Data { get; }
    public string? Warning { get; }

    public LoadResult(WorkshopData data, string? warning = null)
    {
        Data = data;
        Warning = warning;
    }
}

public interface IDataStore
{
    Task<LoadResult> LoadAsync();
    Task SaveAsync(WorkshopData data);
}
