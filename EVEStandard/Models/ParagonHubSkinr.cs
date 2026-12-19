using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Listing of a character's Paragon Hub SKINR listings
    /// </summary>
    public class CharactersParagonHubSkinr : ModelBase<CharactersParagonHubSkinr>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// Page of SKINR listings the character has posted
        /// </summary>
        [JsonPropertyName("listings")]
        public List<CharactersParagonHubSkinrItem> Listings { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Paragon Hub SKINR listing posted by a character
    /// </summary>
    public class CharactersParagonHubSkinrItem : ModelBase<CharactersParagonHubSkinrItem>
    {
        #region Properties

        /// <summary>
        /// When the listing was created
        /// </summary>
        [JsonPropertyName("created")]
        public DateTime Created { get; set; }

        /// <summary>
        /// When the listing expires
        /// </summary>
        [JsonPropertyName("expires")]
        public DateTime Expires { get; set; }

        /// <summary>
        /// Unique identifier of the listing
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// When this listing was last retrieved from the game
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Asking price of the listing
        /// </summary>
        [JsonPropertyName("price")]
        public ParagonHubSkinrPrice Price { get; set; }

        /// <summary>
        /// How many licenses remain in this listing
        /// </summary>
        [JsonPropertyName("quantity")]
        public long Quantity { get; set; }

        /// <summary>
        /// Character that posted the listing
        /// </summary>
        [JsonPropertyName("seller_id")]
        public long SellerId { get; set; }

        /// <summary>
        /// SKINR license identifier
        /// </summary>
        [JsonPropertyName("skinr_id")]
        public string SkinrId { get; set; }

        /// <summary>
        /// Lifecycle state of the listing
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        /// <summary>
        /// Who the listing is visible to
        /// </summary>
        [JsonPropertyName("target")]
        public ParagonHubSkinrTarget Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of public Paragon Hub SKINR listings
    /// </summary>
    public class ParagonHubSkinr : ModelBase<ParagonHubSkinr>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// Page of public SKINR listings
        /// </summary>
        [JsonPropertyName("listings")]
        public List<ParagonHubSkinrInternalItem> Listings { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of Paragon Hub SKINR listings targeted at an alliance
    /// </summary>
    public class ParagonHubSkinrAlliances : ModelBase<ParagonHubSkinrAlliances>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// Page of SKINR listings targeted at the alliance
        /// </summary>
        [JsonPropertyName("listings")]
        public List<ParagonHubSkinrInternalItem> Listings { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of Paragon Hub SKINR listings targeted at a character
    /// </summary>
    public class ParagonHubSkinrCharacters : ModelBase<ParagonHubSkinrCharacters>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// Page of SKINR listings targeted at the character
        /// </summary>
        [JsonPropertyName("listings")]
        public List<ParagonHubSkinrInternalItem> Listings { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of Paragon Hub SKINR listings targeted at a corporation
    /// </summary>
    public class ParagonHubSkinrCorporations : ModelBase<ParagonHubSkinrCorporations>
    {
        #region Properties

        /// <summary>
        /// Cursor information for pagination
        /// </summary>
        [JsonPropertyName("cursor")]
        public Cursor Cursor { get; set; }

        /// <summary>
        /// Page of SKINR listings targeted at the corporation
        /// </summary>
        [JsonPropertyName("listings")]
        public List<ParagonHubSkinrInternalItem> Listings { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Paragon Hub SKINR listing
    /// </summary>
    public class ParagonHubSkinrInternalItem : ModelBase<ParagonHubSkinrInternalItem>
    {
        #region Properties

        /// <summary>
        /// When the listing was created
        /// </summary>
        [JsonPropertyName("created")]
        public DateTime Created { get; set; }

        /// <summary>
        /// When the listing expires
        /// </summary>
        [JsonPropertyName("expires")]
        public DateTime Expires { get; set; }

        /// <summary>
        /// Unique identifier of the listing
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// When this listing was last retrieved from the game
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Asking price of the listing
        /// </summary>
        [JsonPropertyName("price")]
        public ParagonHubSkinrPrice Price { get; set; }

        /// <summary>
        /// How many licenses remain in this listing
        /// </summary>
        [JsonPropertyName("quantity")]
        public long Quantity { get; set; }

        /// <summary>
        /// Character that posted the listing
        /// </summary>
        [JsonPropertyName("seller_id")]
        public long SellerId { get; set; }

        /// <summary>
        /// SKINR license identifier
        /// </summary>
        [JsonPropertyName("skinr_id")]
        public string SkinrId { get; set; }

        /// <summary>
        /// Lifecycle state of the listing
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Asking price of a Paragon Hub listing (one of the variants is present)
    /// </summary>
    public class ParagonHubSkinrPrice : ModelBase<ParagonHubSkinrPrice>
    {
        #region Properties

        /// <summary>
        /// Price in ISK
        /// </summary>
        [JsonPropertyName("isk")]
        public double? Isk { get; set; }

        /// <summary>
        /// Price in PLEX
        /// </summary>
        [JsonPropertyName("plex")]
        public long? Plex { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Visibility target of a Paragon Hub listing (one of the variants is present)
    /// </summary>
    public class ParagonHubSkinrTarget : ModelBase<ParagonHubSkinrTarget>
    {
        #region Properties

        /// <summary>
        /// Character the listing is visible to
        /// </summary>
        [JsonPropertyName("character_id")]
        public long? CharacterId { get; set; }

        /// <summary>
        /// Corporation the listing is visible to
        /// </summary>
        [JsonPropertyName("corporation_id")]
        public long? CorporationId { get; set; }

        /// <summary>
        /// Alliance the listing is visible to
        /// </summary>
        [JsonPropertyName("alliance_id")]
        public long? AllianceId { get; set; }

        /// <summary>
        /// Whether the listing is visible to everyone
        /// </summary>
        [JsonPropertyName("public")]
        public bool? Public { get; set; }

        #endregion Properties
    }
}
