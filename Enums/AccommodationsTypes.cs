using System.Text.Json.Serialization;

namespace BeinHazmanimFinderAPI.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum AccommodationsTypes
    {
        Default,
        Hotel,
        VacationApartment,
        GuestHouse,
        Zimmer,
        Resort,
        Hostel
    }
}