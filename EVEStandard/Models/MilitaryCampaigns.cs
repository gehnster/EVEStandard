using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Listing of a character's military campaign objective participation
    /// </summary>
    public class CharactersMilitaryCampaignsObjectivesListing : ModelBase<CharactersMilitaryCampaignsObjectivesListing>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// List of military campaign objectives
        /// </summary>
        [JsonPropertyName("objectives")]
        public List<CharactersMilitaryCampaignsObjectivesParticipationCharacterobjective> Objectives { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// A character's participation in a military campaign objective
    /// </summary>
    public class CharactersMilitaryCampaignsObjectivesParticipation : ModelBase<CharactersMilitaryCampaignsObjectivesParticipation>
    {
        #region Properties

        /// <summary>
        /// Campaign's ID
        /// </summary>
        [JsonPropertyName("campaign_id")]
        public string CampaignId { get; set; }

        /// <summary>
        /// The character's cumulative contribution
        /// </summary>
        [JsonPropertyName("contributed")]
        public long Contributed { get; set; }

        /// <summary>
        /// Objective's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Whether the character is currently committed to the objective
        /// </summary>
        [JsonPropertyName("is_committed")]
        public bool IsCommitted { get; set; }

        /// <summary>
        /// Moment this information was last modified
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// A character's participation in a military campaign objective (listing item)
    /// </summary>
    public class CharactersMilitaryCampaignsObjectivesParticipationCharacterobjective : ModelBase<CharactersMilitaryCampaignsObjectivesParticipationCharacterobjective>
    {
        #region Properties

        /// <summary>
        /// Campaign's ID
        /// </summary>
        [JsonPropertyName("campaign_id")]
        public string CampaignId { get; set; }

        /// <summary>
        /// The character's cumulative contribution
        /// </summary>
        [JsonPropertyName("contributed")]
        public long Contributed { get; set; }

        /// <summary>
        /// Objective's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Whether the character is currently committed to the objective
        /// </summary>
        [JsonPropertyName("is_committed")]
        public bool IsCommitted { get; set; }

        /// <summary>
        /// Moment this information was last modified
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of active military campaigns
    /// </summary>
    public class MilitaryCampaignsListing : ModelBase<MilitaryCampaignsListing>
    {
        #region Properties

        /// <summary>
        /// List of military campaigns
        /// </summary>
        [JsonPropertyName("campaigns")]
        public List<MilitaryCampaignsDetailCampaign> Campaigns { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Details of a military campaign
    /// </summary>
    public class MilitaryCampaignsDetail : ModelBase<MilitaryCampaignsDetail>
    {
        #region Properties

        /// <summary>
        /// Moment the campaign transitioned to a non-active state
        /// </summary>
        [JsonPropertyName("finished")]
        public DateTime? Finished { get; set; }

        /// <summary>
        /// Campaign's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Campaign's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public long Progress { get; set; }

        /// <summary>
        /// Moment the campaign started
        /// </summary>
        [JsonPropertyName("started")]
        public DateTime? Started { get; set; }

        /// <summary>
        /// Campaign's state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// A military campaign (listing item)
    /// </summary>
    public class MilitaryCampaignsDetailCampaign : ModelBase<MilitaryCampaignsDetailCampaign>
    {
        #region Properties

        /// <summary>
        /// Moment the campaign transitioned to a non-active state
        /// </summary>
        [JsonPropertyName("finished")]
        public DateTime? Finished { get; set; }

        /// <summary>
        /// Campaign's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Campaign's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public long Progress { get; set; }

        /// <summary>
        /// Moment the campaign started
        /// </summary>
        [JsonPropertyName("started")]
        public DateTime? Started { get; set; }

        /// <summary>
        /// Campaign's state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of objectives for a military campaign
    /// </summary>
    public class MilitaryCampaignsObjectivesListing : ModelBase<MilitaryCampaignsObjectivesListing>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// List of military campaign objectives
        /// </summary>
        [JsonPropertyName("objectives")]
        public List<MilitaryCampaignsObjectivesDetailObjective> Objectives { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Details of a military campaign objective
    /// </summary>
    public class MilitaryCampaignsObjectivesDetail : ModelBase<MilitaryCampaignsObjectivesDetail>
    {
        #region Properties

        /// <summary>
        /// Moment the objective transitioned to a non-active state
        /// </summary>
        [JsonPropertyName("finished")]
        public DateTime? Finished { get; set; }

        /// <summary>
        /// Objective's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Objective's last modified
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Objective's participants
        /// </summary>
        [JsonPropertyName("participants")]
        public MilitaryCampaignsObjectivesDetailParticipants Participants { get; set; }

        /// <summary>
        /// Objective's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public long Progress { get; set; }

        /// <summary>
        /// Moment the objective started
        /// </summary>
        [JsonPropertyName("started")]
        public DateTime? Started { get; set; }

        /// <summary>
        /// Objective's state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// A military campaign objective (listing item)
    /// </summary>
    public class MilitaryCampaignsObjectivesDetailObjective : ModelBase<MilitaryCampaignsObjectivesDetailObjective>
    {
        #region Properties

        /// <summary>
        /// Moment the objective transitioned to a non-active state
        /// </summary>
        [JsonPropertyName("finished")]
        public DateTime? Finished { get; set; }

        /// <summary>
        /// Objective's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Objective's last modified
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Objective's participants
        /// </summary>
        [JsonPropertyName("participants")]
        public MilitaryCampaignsObjectivesDetailParticipants Participants { get; set; }

        /// <summary>
        /// Objective's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public long Progress { get; set; }

        /// <summary>
        /// Moment the objective started
        /// </summary>
        [JsonPropertyName("started")]
        public DateTime? Started { get; set; }

        /// <summary>
        /// Objective's state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Participant counts for a military campaign objective
    /// </summary>
    public class MilitaryCampaignsObjectivesDetailParticipants : ModelBase<MilitaryCampaignsObjectivesDetailParticipants>
    {
        #region Properties

        /// <summary>
        /// Number of currently committed participants
        /// </summary>
        [JsonPropertyName("committed")]
        public long Committed { get; set; }

        /// <summary>
        /// Number of participants with at least one contribution
        /// </summary>
        [JsonPropertyName("contributors")]
        public long Contributors { get; set; }

        /// <summary>
        /// Number of participants (including those that resigned)
        /// </summary>
        [JsonPropertyName("total")]
        public long Total { get; set; }

        #endregion Properties
    }
}
