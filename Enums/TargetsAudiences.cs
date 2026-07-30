using System.Text.Json.Serialization;

namespace BeinHazmanimFinderAPI.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TargetsAudiences
    {
        Default,
        Families, 
        Children, 
        Youth,
        Adults, 
        Men, 
        Women
    }
}