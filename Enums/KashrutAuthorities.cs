using System.Text.Json.Serialization;

namespace BeinHazmanimFinderAPI.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum KashrutAuthorities
    {
        Default,
        EidaCharedit,
        RavRubin,
        RavLandau,
        BadatzMehadrin,
        LocalKehillah
    }
}