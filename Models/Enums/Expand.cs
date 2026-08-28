using System.Text.Json.Serialization;
using Frankfurter.Core.Enum;

namespace Frankfurter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Expand>))]
public sealed record Expand : StringEnum<Expand>
{
    private Expand(string value) : base(value)
    {
    }

    public static readonly Expand Providers = new("providers");

    public static Expand FromValue(string value) => FromValueCore(value);
}
