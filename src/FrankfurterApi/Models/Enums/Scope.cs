using System;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Enum;

namespace FrankfurterApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed record Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope All = new("all");

    public TResult Match<TResult>(Func<TResult> onAll, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action<string> otherwise)
    {
        if (this == All) onAll();
        else otherwise(Value);
    }
}
