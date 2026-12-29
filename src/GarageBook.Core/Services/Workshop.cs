using GarageBook.Core.Models;
using GarageBook.Core.Storage;

namespace GarageBook.Core.Services;

/// <summary>
/// Holds the current data. Every change goes through <see cref="ChangeAsync"/>:
/// change a copy, save the copy, and only then use it. If a rule or the save fails,
/// the program keeps the old data and the screen stays correct.
/// </summary>
public class Workshop
{
    private readonly IDataStore _store;
    private readonly SemaphoreSlim _gate = new(1, 1);

    public WorkshopData Data { get; private set; } = new();

    /// <summary>Raised after every successful save. The main window uses it to refresh the page.</summary>
    public event EventHandler? Changed;

    public Workshop(IDataStore store)
    {
        _store = store;
    }

    /// <summary>Loads the file and returns a warning text, or null when all is well.</summary>
    public async Task<string?> LoadAsync()
    {
        var result = await _store.LoadAsync();
        Data = result.Data;
        return result.Warning;
    }

    public async Task ChangeAsync(Action<WorkshopData> change)
    {
        await _gate.WaitAsync();
        try
        {
            var copy = WorkshopJson.Clone(Data);
            change(copy);
            await _store.SaveAsync(copy);
            Data = copy;
        }
        finally
        {
            _gate.Release();
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public async Task ReplaceAsync(WorkshopData newData)
    {
        await _gate.WaitAsync();
        try
        {
            await _store.SaveAsync(newData);
            Data = newData;
        }
        finally
        {
            _gate.Release();
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public bool IsSaving => _gate.CurrentCount == 0;

    public async Task WaitForSaveAsync()
    {
        await _gate.WaitAsync();
        _gate.Release();
    }
}
