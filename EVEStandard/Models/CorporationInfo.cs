using System;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    public class CorporationInfo : ModelBase<CorporationInfo>
    {
        #region Properties

        /// <summary>
        /// ID of the alliance that corporation is a member of, if any
        /// </summary>
        /// <value>ID of the alliance that corporation is a member of, if any</value>
        [JsonPropertyName("alliance_id")]
        public long? AllianceId { get; set; }

        /// <summary>
        /// ceo_id integer
        /// </summary>
        /// <value>ceo_id integer</value>
        [JsonPropertyName("ceo_id")]
        public long? CeoId { get; set; }

        /// <summary>
        /// creator_id integer
        /// </summary>
        /// <value>creator_id integer</value>
        [JsonPropertyName("creator_id")]
        public long? CreatorId { get; set; }

        /// <summary>
        /// date_founded string
        /// </summary>
        /// <value>date_founded string</value>
        [JsonPropertyName("date_founded")]
        public DateTime? DateFounded { get; set; }

        /// <summary>
        /// description string
        /// </summary>
        /// <value>description string</value>
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// enlisted_faction_id integer
        /// </summary>
        /// <value>enlisted_faction_id integer</value>
        [JsonPropertyName("enlisted_faction_id")]
        public long? EnlistedFactionId { get; set; }

        /// <summary>
        /// faction_id integer
        /// </summary>
        /// <value>faction_id integer</value>
        [Obsolete("Use EnlistedFactionId for compatibility date 2026-11-19 and later. Retained for older compatibility dates.")]
        [JsonPropertyName("faction_id")]
        public long? FactionId { get; set; }

        /// <summary>
        /// Corporation's friendly fire status
        /// </summary>
        /// <value>Corporation's friendly fire status</value>
        [JsonPropertyName("friendly_fire")]
        public string FriendlyFire { get; set; }

        /// <summary>
        /// home_station_id integer
        /// </summary>
        /// <value>home_station_id integer</value>
        [JsonPropertyName("home_station_id")]
        public long HomeStationId { get; set; }

        /// <summary>
        /// member_count integer
        /// </summary>
        /// <value>member_count integer</value>
        [JsonPropertyName("member_count")]
        public long MemberCount { get; set; }

        /// <summary>
        /// the full name of the corporation
        /// </summary>
        /// <value>the full name of the corporation</value>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Corporation's palette
        /// </summary>
        /// <value>Corporation's palette</value>
        [JsonPropertyName("palette")]
        public CorporationPalette Palette { get; set; }

        /// <summary>
        /// shares integer
        /// </summary>
        /// <value>shares integer</value>
        [JsonPropertyName("shares")]
        public long Shares { get; set; }

        /// <summary>
        /// Corporation's state
        /// </summary>
        /// <value>Corporation's state</value>
        [JsonPropertyName("state")]
        public string State { get; set; }

        /// <summary>
        /// Corporation's tax rates
        /// </summary>
        /// <value>Corporation's tax rates</value>
        [JsonPropertyName("tax_rates")]
        public CorporationTaxRates TaxRates { get; set; }

        /// <summary>
        /// tax_rate number
        /// </summary>
        /// <value>tax_rate number</value>
        [Obsolete("Use TaxRates for compatibility date 2026-11-19 and later. Retained for older compatibility dates.")]
        [JsonPropertyName("tax_rate")]
        public float TaxRate { get; set; }

        /// <summary>
        /// the short name of the corporation
        /// </summary>
        /// <value>the short name of the corporation</value>
        [JsonPropertyName("ticker")]
        public string Ticker { get; set; }

        /// <summary>
        /// Corporation's type
        /// </summary>
        /// <value>Corporation's type</value>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        /// <summary>
        /// url string
        /// </summary>
        /// <value>url string</value>
        [JsonPropertyName("url")]
        public string Url { get; set; }

        /// <summary>
        /// war_eligible boolean
        /// </summary>
        /// <value>war_eligible boolean</value>
        [JsonPropertyName("war_eligible")]
        public bool WarEligible { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Corporation palette colors
    /// </summary>
    public class CorporationPalette : ModelBase<CorporationPalette>
    {
        #region Properties

        /// <summary>
        /// Main palette color (#rrggbb)
        /// </summary>
        [JsonPropertyName("main_color")]
        public string MainColor { get; set; }

        /// <summary>
        /// Secondary palette color (#rrggbb)
        /// </summary>
        [JsonPropertyName("secondary_color")]
        public string SecondaryColor { get; set; }

        /// <summary>
        /// Tertiary palette color (#rrggbb)
        /// </summary>
        [JsonPropertyName("tertiary_color")]
        public string TertiaryColor { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Corporation tax rates
    /// </summary>
    public class CorporationTaxRates : ModelBase<CorporationTaxRates>
    {
        #region Properties

        /// <summary>
        /// ISK tax rate (0.0% - 100.0%)
        /// </summary>
        [JsonPropertyName("isk")]
        public double Isk { get; set; }

        /// <summary>
        /// Loyalty point tax rate (0.0% - 100.0%)
        /// </summary>
        [JsonPropertyName("loyalty_point")]
        public double LoyaltyPoint { get; set; }

        #endregion Properties
    }
}
