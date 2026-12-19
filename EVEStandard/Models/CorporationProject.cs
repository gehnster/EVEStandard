using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Listing of corporation projects
    /// </summary>
    public class CorporationsProjectsListing : ModelBase<CorporationsProjectsListing>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// List of projects
        /// </summary>
        [JsonPropertyName("projects")]
        public List<CorporationProject> Projects { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Corporation project information
    /// </summary>
    public class CorporationProject : ModelBase<CorporationProject>
    {
        #region Properties

        /// <summary>
        /// Project's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Moment this project was last modified. Project contributions also count as a modification
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Project's name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Project's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public CorporationProjectProgress Progress { get; set; }

        /// <summary>
        /// Project's reward
        /// </summary>
        [JsonPropertyName("reward")]
        public CorporationProjectReward Reward { get; set; }

        /// <summary>
        /// Project's current state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Corporation project progress
    /// </summary>
    public class CorporationProjectProgress : ModelBase<CorporationProjectProgress>
    {
        #region Properties

        /// <summary>
        /// Current progress
        /// </summary>
        [JsonPropertyName("current")]
        public long Current { get; set; }

        /// <summary>
        /// Desired progress
        /// </summary>
        [JsonPropertyName("desired")]
        public long Desired { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Corporation project reward information
    /// </summary>
    public class CorporationProjectReward : ModelBase<CorporationProjectReward>
    {
        #region Properties

        /// <summary>
        /// Original amount of ISK that was reserved for this project
        /// </summary>
        [JsonPropertyName("initial")]
        public double Initial { get; set; }

        /// <summary>
        /// Remaining ISK to be awarded
        /// </summary>
        [JsonPropertyName("remaining")]
        public double Remaining { get; set; }

        #endregion Properties
    }
}
