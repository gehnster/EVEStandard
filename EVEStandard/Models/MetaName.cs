using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// The current name of ESI and the history of its previous names
    /// </summary>
    public class MetaName : ModelBase<MetaName>
    {
        #region Properties

        /// <summary>
        /// The name ESI is going by today. It was almost certainly something else last time you looked.
        /// </summary>
        [JsonPropertyName("current")]
        public string Current { get; set; }

        /// <summary>
        /// Every name ESI has ever gone by, newest first. It has never once been the same twice.
        /// </summary>
        [JsonPropertyName("history")]
        public List<MetaNameEntry> History { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// A previous name of ESI
    /// </summary>
    public class MetaNameEntry : ModelBase<MetaNameEntry>
    {
        #region Properties

        /// <summary>
        /// The date ESI started insisting on this name (UTC-11).
        /// </summary>
        [JsonPropertyName("date")]
        public string Date { get; set; }

        /// <summary>
        /// What those three letters allegedly stood for at the time.
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        #endregion Properties
    }
}
