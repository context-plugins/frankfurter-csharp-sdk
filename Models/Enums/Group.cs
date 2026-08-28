using System.Text.Json.Serialization;
using Frankfurter.Core.Enum;

namespace Frankfurter.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Group>))]
public sealed record Group : StringEnum<Group>
{
    private Group(string value) : base(value)
    {
    }

    public static readonly Group Week = new("week");

    public static readonly Group Month = new("month");

    public static Group FromValue(string value) => FromValueCore(value);
}
