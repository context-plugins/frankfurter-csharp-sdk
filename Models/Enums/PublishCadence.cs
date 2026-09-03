using System.Text.Json.Serialization;
using FrankfurterApi.Core.Enum;

namespace FrankfurterApi.Models.Enums;

/// <summary>
/// How often the provider publishes rates. Determines the unit of publishes_missed: a count of days, ISO weeks, or calendar months. Null for historical-only providers with no scheduled cadence.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublishCadence>))]
public sealed record PublishCadence : StringEnum<PublishCadence>
{
    private PublishCadence(string value) : base(value)
    {
    }

    public static readonly PublishCadence Daily = new("daily");

    public static readonly PublishCadence Weekly = new("weekly");

    public static readonly PublishCadence Monthly = new("monthly");

    public static PublishCadence FromValue(string value) => FromValueCore(value);
}
