using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Cursor information for cursor-based pagination
    /// </summary>
    public class Cursor : ModelBase<Cursor>
    {
        #region Properties

        /// <summary>
        /// Cursor to use as 'after' in your next request, to continue walking forwards in time.
        /// </summary>
        [JsonPropertyName("after")]
        public string After { get; set; }

        /// <summary>
        /// Cursor to use as 'before' in your next request, to continue walking backwards in time.
        /// </summary>
        [JsonPropertyName("before")]
        public string Before { get; set; }

        #endregion Properties
    }
}
