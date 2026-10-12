using System;
using System.Text.Json.Serialization;
using FrankfurterApi.Core.Enum;

namespace FrankfurterApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Group>))]
public sealed record Group : OpenStringEnum<Group>
{
    private Group(string value) : base(value)
    {
    }

    public static readonly Group Week = new("week");

    public static readonly Group Month = new("month");

    public TResult Match<TResult>(Func<TResult> onWeek, Func<TResult> onMonth, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Week => onWeek(),
            _ when this == Month => onMonth(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeek, Action onMonth, Action<string> otherwise)
    {
        if (this == Week) onWeek();
        else if (this == Month) onMonth();
        else otherwise(Value);
    }
}
