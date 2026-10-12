using System;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Enum;

namespace FrankfurterApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Expand>))]
public sealed record Expand : OpenStringEnum<Expand>
{
    private Expand(string value) : base(value)
    {
    }

    public static readonly Expand Providers = new("providers");

    public TResult Match<TResult>(Func<TResult> onProviders, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Providers => onProviders(),
            _ => otherwise(Value)
        };

    public void Match(Action onProviders, Action<string> otherwise)
    {
        if (this == Providers) onProviders();
        else otherwise(Value);
    }
}
