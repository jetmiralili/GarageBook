namespace GarageBook.Core;

/// <summary>
/// Thrown when input or an action breaks a workshop rule.
/// The message is written for the user, so the UI can show it directly.
/// </summary>
public class RuleException : Exception
{
    /// <summary>Field name and message, used to mark the wrong inputs in a dialog.</summary>
    public IReadOnlyDictionary<string, string> Fields { get; }

    public RuleException(string message) : base(message)
    {
        Fields = new Dictionary<string, string>();
    }

    public RuleException(IReadOnlyDictionary<string, string> fields)
        : base(string.Join(Environment.NewLine, fields.Values))
    {
        Fields = fields;
    }
}

/// <summary>Collects all wrong fields first, so the user sees every problem at once.</summary>
public class FieldChecker
{
    private readonly Dictionary<string, string> _errors = new();

    public void Check(bool isValid, string field, string message)
    {
        if (!isValid && !_errors.ContainsKey(field))
            _errors.Add(field, message);
    }

    public void ThrowIfAny()
    {
        if (_errors.Count > 0)
            throw new RuleException(_errors);
    }
}
