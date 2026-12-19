using System;
using System.Text.Json.Serialization;

namespace EVEStandard.Enumerations
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EventResponse
    {
        accepted,
        declined,
        tentative,
        [Obsolete("Not a valid response value for PUT calendar event requests. Retained for backwards compatibility when reading older data.")]
        not_responded
    }
}