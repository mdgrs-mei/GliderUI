using System.ComponentModel;
using System.Reflection;

namespace GliderUI.Server;

#pragma warning disable CA1515 // Consider making public types internal
public sealed class DataSource : INotifyPropertyChanged, IReflectableType
#pragma warning restore CA1515
{
    private readonly Dictionary<string, object?> _members = [];

    public event PropertyChangedEventHandler? PropertyChanged;

    public object? GetMember(string memberName)
    {
        ArgumentNullException.ThrowIfNull(memberName);

        // Make binding case-insensitive as variable names in PowerShell are case-insensitive.
        string upperName = memberName.ToUpperInvariant();

        if (_members.TryGetValue(upperName, out object? value))
        {
            return value;
        }
        else
        {
            return null;
        }
    }

    public void SetMember(string memberName, object? value)
    {
        ArgumentNullException.ThrowIfNull(memberName);

        string upperName = memberName.ToUpperInvariant();

        _members[upperName] = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(upperName));
    }

    // To make dynamic properties discoverable by Avalonia, implement IReflectableType.
    public TypeInfo GetTypeInfo()
    {
        return new DataSourceTypeInfo(this);
    }

    internal string[] GetMemberNames()
    {
        return [.. _members.Keys];
    }
}
