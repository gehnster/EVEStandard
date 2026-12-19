using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Listing of a character's owned SKINR licenses
    /// </summary>
    public class CharactersCosmeticsSkinr : ModelBase<CharactersCosmeticsSkinr>
    {
        #region Properties

        /// <summary>
        /// SKINR licenses the character owns
        /// </summary>
        [JsonPropertyName("licenses")]
        public List<CharactersCosmeticsSkinrItem> Licenses { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// SKINR license owned by a character
    /// </summary>
    public class CharactersCosmeticsSkinrItem : ModelBase<CharactersCosmeticsSkinrItem>
    {
        #region Properties

        /// <summary>
        /// Whether this SKINR is activated
        /// </summary>
        [JsonPropertyName("activated")]
        public bool Activated { get; set; }

        /// <summary>
        /// SKINR identifier
        /// </summary>
        [JsonPropertyName("skinr_id")]
        public string SkinrId { get; set; }

        /// <summary>
        /// Number of unactivated copies of this SKINR
        /// </summary>
        [JsonPropertyName("unactivated")]
        public long Unactivated { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Listing of a character's owned SKINR component licenses
    /// </summary>
    public class CharactersCosmeticsSkinrComponents : ModelBase<CharactersCosmeticsSkinrComponents>
    {
        #region Properties

        /// <summary>
        /// SKINR component licenses the character owns
        /// </summary>
        [JsonPropertyName("licenses")]
        public List<CharactersCosmeticsSkinrComponentsItem> Licenses { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// SKINR component license owned by a character
    /// </summary>
    public class CharactersCosmeticsSkinrComponentsItem : ModelBase<CharactersCosmeticsSkinrComponentsItem>
    {
        #region Properties

        /// <summary>
        /// ID of the component (see SDE for details)
        /// </summary>
        [JsonPropertyName("component_id")]
        public long ComponentId { get; set; }

        /// <summary>
        /// Remaining uses of this license
        /// </summary>
        [JsonPropertyName("runs")]
        public CharactersCosmeticsSkinrComponentsItemRuns Runs { get; set; }

        /// <summary>
        /// Kind of component (nanocoating or pattern)
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Remaining uses of a SKINR component license (one of the variants is present)
    /// </summary>
    public class CharactersCosmeticsSkinrComponentsItemRuns : ModelBase<CharactersCosmeticsSkinrComponentsItemRuns>
    {
        #region Properties

        /// <summary>
        /// Runs remaining on license
        /// </summary>
        [JsonPropertyName("remaining")]
        public long? Remaining { get; set; }

        /// <summary>
        /// Whether the license has unlimited uses
        /// </summary>
        [JsonPropertyName("unlimited")]
        public bool? Unlimited { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// All attributes of a SKINR license
    /// </summary>
    public class CosmeticsSkinr : ModelBase<CosmeticsSkinr>
    {
        #region Properties

        /// <summary>
        /// SKINR creator character ID
        /// </summary>
        [JsonPropertyName("creator_id")]
        public long CreatorId { get; set; }

        /// <summary>
        /// SKINR ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// SKINR layout
        /// </summary>
        [JsonPropertyName("layout")]
        public CosmeticsSkinrLayout Layout { get; set; }

        /// <summary>
        /// SKINR line name
        /// </summary>
        [JsonPropertyName("line")]
        public string Line { get; set; }

        /// <summary>
        /// SKINR name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// ID of the ship hull
        /// </summary>
        [JsonPropertyName("ship_type_id")]
        public long ShipTypeId { get; set; }

        /// <summary>
        /// SKINR tier
        /// </summary>
        [JsonPropertyName("tier")]
        public CosmeticsSkinrTier Tier { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Layout of a SKINR license
    /// </summary>
    public class CosmeticsSkinrLayout : ModelBase<CosmeticsSkinrLayout>
    {
        #region Properties

        /// <summary>
        /// Blend mode to use when compositing patterns
        /// </summary>
        [JsonPropertyName("pattern_blend_mode")]
        public string PatternBlendMode { get; set; }

        /// <summary>
        /// Cosmetic slots in the layout
        /// </summary>
        [JsonPropertyName("slots")]
        public List<CosmeticsSkinrLayoutslot> Slots { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Cosmetic slot in a SKINR layout
    /// </summary>
    public class CosmeticsSkinrLayoutslot : ModelBase<CosmeticsSkinrLayoutslot>
    {
        #region Properties

        /// <summary>
        /// Configuration of the cosmetic slot
        /// </summary>
        [JsonPropertyName("configuration")]
        public CosmeticsSkinrLayoutslotConfiguration Configuration { get; set; }

        /// <summary>
        /// ID of cosmetic slot (see SDE for details)
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Cosmetic slot configuration (one of the variants is present)
    /// </summary>
    public class CosmeticsSkinrLayoutslotConfiguration : ModelBase<CosmeticsSkinrLayoutslotConfiguration>
    {
        #region Properties

        /// <summary>
        /// Nanocoating configuration
        /// </summary>
        [JsonPropertyName("nanocoating")]
        public CosmeticsSkinrSlotnanocoating Nanocoating { get; set; }

        /// <summary>
        /// Pattern configuration
        /// </summary>
        [JsonPropertyName("pattern")]
        public CosmeticsSkinrSlotpattern Pattern { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Configuration of a pattern component in a SKINR slot
    /// </summary>
    public class CosmeticsSkinrPatternconfiguration : ModelBase<CosmeticsSkinrPatternconfiguration>
    {
        #region Properties

        /// <summary>
        /// Whether to mirror the UV coordinates
        /// </summary>
        [JsonPropertyName("mirrored")]
        public bool Mirrored { get; set; }

        /// <summary>
        /// How the pattern is mapped onto the ship hull
        /// </summary>
        [JsonPropertyName("projection")]
        public CosmeticsSkinrPatternprojection Projection { get; set; }

        /// <summary>
        /// Transformation applied to the pattern
        /// </summary>
        [JsonPropertyName("transform")]
        public CosmeticsSkinrPatterntransform Transform { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Pattern projection onto cosmetic slots
    /// </summary>
    public class CosmeticsSkinrPatternprojection : ModelBase<CosmeticsSkinrPatternprojection>
    {
        #region Properties

        /// <summary>
        /// Whether the pattern is projected on cosmetic slot 1
        /// </summary>
        [JsonPropertyName("slot1")]
        public bool Slot1 { get; set; }

        /// <summary>
        /// Whether the pattern is projected on cosmetic slot 2
        /// </summary>
        [JsonPropertyName("slot2")]
        public bool Slot2 { get; set; }

        /// <summary>
        /// Whether the pattern is projected on cosmetic slot 3
        /// </summary>
        [JsonPropertyName("slot3")]
        public bool Slot3 { get; set; }

        /// <summary>
        /// Whether the pattern is projected on cosmetic slot 4
        /// </summary>
        [JsonPropertyName("slot4")]
        public bool Slot4 { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Transformation applied to a pattern
    /// </summary>
    public class CosmeticsSkinrPatterntransform : ModelBase<CosmeticsSkinrPatterntransform>
    {
        #region Properties

        /// <summary>
        /// Translation applied to the pattern
        /// </summary>
        [JsonPropertyName("position")]
        public CosmeticsSkinrVector3 Position { get; set; }

        /// <summary>
        /// Rotation applied to the pattern
        /// </summary>
        [JsonPropertyName("rotation")]
        public CosmeticsSkinrVector4 Rotation { get; set; }

        /// <summary>
        /// Scaling applied to the pattern
        /// </summary>
        [JsonPropertyName("scaling")]
        public CosmeticsSkinrVector3 Scaling { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Nanocoating component configuration
    /// </summary>
    public class CosmeticsSkinrSlotnanocoating : ModelBase<CosmeticsSkinrSlotnanocoating>
    {
        #region Properties

        /// <summary>
        /// ID of nanocoating component (see SDE for details)
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Pattern component configuration
    /// </summary>
    public class CosmeticsSkinrSlotpattern : ModelBase<CosmeticsSkinrSlotpattern>
    {
        #region Properties

        /// <summary>
        /// Pattern component configuration
        /// </summary>
        [JsonPropertyName("configuration")]
        public CosmeticsSkinrPatternconfiguration Configuration { get; set; }

        /// <summary>
        /// ID of pattern component (see SDE for details)
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// SKINR tier
    /// </summary>
    public class CosmeticsSkinrTier : ModelBase<CosmeticsSkinrTier>
    {
        #region Properties

        /// <summary>
        /// SKINR tier level
        /// </summary>
        [JsonPropertyName("level")]
        public long Level { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Three-dimensional vector
    /// </summary>
    public class CosmeticsSkinrVector3 : ModelBase<CosmeticsSkinrVector3>
    {
        #region Properties

        /// <summary>
        /// X coordinate
        /// </summary>
        [JsonPropertyName("x")]
        public double X { get; set; }

        /// <summary>
        /// Y coordinate
        /// </summary>
        [JsonPropertyName("y")]
        public double Y { get; set; }

        /// <summary>
        /// Z coordinate
        /// </summary>
        [JsonPropertyName("z")]
        public double Z { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Four-dimensional vector
    /// </summary>
    public class CosmeticsSkinrVector4 : ModelBase<CosmeticsSkinrVector4>
    {
        #region Properties

        /// <summary>
        /// W coordinate
        /// </summary>
        [JsonPropertyName("w")]
        public double W { get; set; }

        /// <summary>
        /// X coordinate
        /// </summary>
        [JsonPropertyName("x")]
        public double X { get; set; }

        /// <summary>
        /// Y coordinate
        /// </summary>
        [JsonPropertyName("y")]
        public double Y { get; set; }

        /// <summary>
        /// Z coordinate
        /// </summary>
        [JsonPropertyName("z")]
        public double Z { get; set; }

        #endregion Properties
    }
}
