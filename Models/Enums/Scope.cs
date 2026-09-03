using System.Text.Json.Serialization;
using FrankfurterApi.Core.Enum;

namespace FrankfurterApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed record Scope : StringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope All = new("all");

    public static Scope FromValue(string value) => FromValueCore(value);
}
