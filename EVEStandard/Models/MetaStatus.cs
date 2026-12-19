using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Health status of each ESI API route
    /// </summary>
    public class MetaStatus : ModelBase<MetaStatus>
    {
        #region Properties

        /// <summary>
        /// List of all API routes and their health status
        /// </summary>
        [JsonPropertyName("routes")]
        public List<MetaStatusRoute> Routes { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Health status of an ESI API route
    /// </summary>
    public class MetaStatusRoute : ModelBase<MetaStatusRoute>
    {
        #region Properties

        /// <summary>
        /// Route's HTTP method
        /// </summary>
        [JsonPropertyName("method")]
        public string Method { get; set; }

        /// <summary>
        /// Route's HTTP path
        /// </summary>
        [JsonPropertyName("path")]
        public string Path { get; set; }

        /// <summary>
        /// Route's health status
        /// </summary>
        [JsonPropertyName("status")]
        public string Status { get; set; }

        #endregion Properties
    }
}
