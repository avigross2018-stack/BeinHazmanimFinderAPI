using System.Text.Json.Serialization;

namespace BeinHazmanimFinderAPI.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Categories
    {
        Default,
        Restaurant,
        WaterPark,
        NatureTrail,
        Museum,
        HistoricalSite,
        AdventurePark,
        BoatTrip,
        VisitorCenter,
        ChildrenActivity
    }
}