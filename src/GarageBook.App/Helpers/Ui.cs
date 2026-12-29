using GarageBook.Core;

namespace GarageBook.App.Helpers;

/// <summary>One place for messages and for running actions safely.</summary>
public static class Ui
{
    /// <summary>Runs an action and shows a friendly message if it fails. Returns true on success.</summary>
    public static async Task<bool> RunAsync(Func<Task> action)
    {
        try
        {
            await action();
            return true;
        }
        catch (Exception ex)
        {
            ShowError(ex);
            return false;
        }
    }

    /// <summary>
    /// Runs the save of a dialog. Wrong fields get an error icon,
    /// and the dialog closes only after a successful save.
    /// </summary>
    public static async Task SaveDialogAsync(Form dialog, Button saveButton, ErrorProvider errors,
        IReadOnlyDictionary<string, Control> inputs, Func<Task> save)
    {
        errors.Clear();
        saveButton.Enabled = false;
        try
        {
            await save();
            dialog.DialogResult = DialogResult.OK;
        }
        catch (RuleException ex) when (ex.Fields.Count > 0)
        {
            foreach (var field in ex.Fields)
            {
                if (inputs.TryGetValue(field.Key, out var input))
                    errors.SetError(input, field.Value);
            }
            ShowError(ex);
        }
        catch (Exception ex)
        {
            ShowError(ex);
        }
        finally
        {
            saveButton.Enabled = true;
        }
    }

    public static void ShowError(Exception ex)
    {
        if (ex is RuleException)
            MessageBox.Show(ex.Message, "GarageBook", MessageBoxButtons.OK, MessageBoxIcon.Information);
        else
            MessageBox.Show("This action did not work.\n\n" + ex.Message, "GarageBook", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirm(IWin32Window owner, string question) =>
        MessageBox.Show(owner, question, "GarageBook", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static string? AskSavePath(IWin32Window owner, string filter, string fileName)
    {
        using var dialog = new SaveFileDialog { Filter = filter, FileName = fileName };
        return dialog.ShowDialog(owner) == DialogResult.OK ? dialog.FileName : null;
    }
}
