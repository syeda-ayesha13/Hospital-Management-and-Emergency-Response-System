using ERS.Middleware;

namespace ERS.Services;

/// <summary>Collects field -> messages and throws one ValidationFailedException (400) at the end.</summary>
public sealed class ErrorBag
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public int Count => _errors.Count;

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var list))
        {
            list = new List<string>();
            _errors[field] = list;
        }

        list.Add(message);
    }

    public void ThrowIfAny()
    {
        if (_errors.Count > 0)
        {
            throw new ValidationFailedException(_errors.ToDictionary(e => e.Key, e => e.Value.ToArray()));
        }
    }
}
