using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EVEStandard.Models
{
    /// <summary>
    /// Detailed information about a corporation project
    /// </summary>
    public class CorporationProjectDetail : ModelBase<CorporationProjectDetail>
    {
        #region Properties

        /// <summary>
        /// Project's ID
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Project's name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Project's current state
        /// </summary>
        [JsonPropertyName("state")]
        public string State { get; set; }

        /// <summary>
        /// Moment this project was last modified. Project contributions also count as a modification
        /// </summary>
        [JsonPropertyName("last_modified")]
        public DateTime LastModified { get; set; }

        /// <summary>
        /// Project's details
        /// </summary>
        [JsonPropertyName("details")]
        public ProjectDetails Details { get; set; }

        /// <summary>
        /// Project's creator
        /// </summary>
        [JsonPropertyName("creator")]
        public ProjectCreator Creator { get; set; }

        /// <summary>
        /// Project's configuration
        /// </summary>
        [JsonPropertyName("configuration")]
        public ProjectConfiguration Configuration { get; set; }

        /// <summary>
        /// Project's progress
        /// </summary>
        [JsonPropertyName("progress")]
        public ProjectProgress Progress { get; set; }

        /// <summary>
        /// Project's contribution settings
        /// </summary>
        [JsonPropertyName("contribution")]
        public ProjectContribution Contribution { get; set; }

        /// <summary>
        /// Project's reward
        /// </summary>
        [JsonPropertyName("reward")]
        public ProjectReward Reward { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project details
    /// </summary>
    public class ProjectDetails : ModelBase<ProjectDetails>
    {
        #region Properties

        /// <summary>
        /// Assigned career path
        /// </summary>
        [JsonPropertyName("career")]
        public string Career { get; set; }

        /// <summary>
        /// Project description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; }

        /// <summary>
        /// Project creation time
        /// </summary>
        [JsonPropertyName("created")]
        public DateTime? Created { get; set; }

        /// <summary>
        /// Project expiration time
        /// </summary>
        [JsonPropertyName("expires")]
        public DateTime? Expires { get; set; }

        /// <summary>
        /// Moment this project transitioned to a non-active state
        /// </summary>
        [JsonPropertyName("finished")]
        public DateTime? Finished { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project creator information
    /// </summary>
    public class ProjectCreator : ModelBase<ProjectCreator>
    {
        #region Properties

        /// <summary>
        /// Character ID of the project creator
        /// </summary>
        [JsonPropertyName("id")]
        public long Id { get; set; }

        /// <summary>
        /// Creator's name
        /// </summary>
        [JsonPropertyName("name")]
        public string Name { get; set; }

        /// <summary>
        /// Character ID of the project creator
        /// </summary>
        [Obsolete("Use Id for compatibility date 2026-11-19 and later. Retained for older compatibility dates.")]
        [JsonPropertyName("character_id")]
        public long CharacterId { get; set; }

        /// <summary>
        /// Corporation ID of the project creator
        /// </summary>
        [Obsolete("Not part of the ESI project creator schema. Retained for backwards compatibility.")]
        [JsonPropertyName("corporation_id")]
        public long? CorporationId { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project configuration (supports multiple types via discriminator)
    /// </summary>
    public class ProjectConfiguration : ModelBase<ProjectConfiguration>
    {
        #region Properties

        /// <summary>
        /// Capture factional warfare complex configuration
        /// </summary>
        [JsonPropertyName("capture_fw_complex")]
        public CaptureFwComplexConfig CaptureFwComplex { get; set; }

        /// <summary>
        /// Damage ship configuration
        /// </summary>
        [JsonPropertyName("damage_ship")]
        public DamageShipConfig DamageShip { get; set; }

        /// <summary>
        /// Defend factional warfare complex configuration
        /// </summary>
        [JsonPropertyName("defend_fw_complex")]
        public DefendFwComplexConfig DefendFwComplex { get; set; }

        /// <summary>
        /// Deliver item configuration
        /// </summary>
        [JsonPropertyName("deliver_item")]
        public DeliverItemConfig DeliverItem { get; set; }

        /// <summary>
        /// Destroy NPC configuration
        /// </summary>
        [JsonPropertyName("destroy_npc")]
        public DestroyNpcConfig DestroyNpc { get; set; }

        /// <summary>
        /// Destroy ship configuration
        /// </summary>
        [JsonPropertyName("destroy_ship")]
        public DestroyShipConfig DestroyShip { get; set; }

        /// <summary>
        /// Earn loyalty point configuration
        /// </summary>
        [JsonPropertyName("earn_loyalty_point")]
        public EarnLoyaltyPointConfig EarnLoyaltyPoint { get; set; }

        /// <summary>
        /// Lost ship configuration
        /// </summary>
        [JsonPropertyName("lost_ship")]
        public LostShipConfig LostShip { get; set; }

        /// <summary>
        /// Manual contribution configuration
        /// </summary>
        [JsonPropertyName("manual")]
        public ManualConfig Manual { get; set; }

        /// <summary>
        /// Manufacture item configuration
        /// </summary>
        [JsonPropertyName("manufacture_item")]
        public ManufactureItemConfig ManufactureItem { get; set; }

        /// <summary>
        /// Mine material configuration
        /// </summary>
        [JsonPropertyName("mine_material")]
        public MineMaterialConfig MineMaterial { get; set; }

        /// <summary>
        /// Remote boost shield configuration
        /// </summary>
        [JsonPropertyName("remote_boost_shield")]
        public RemoteBoostShieldConfig RemoteBoostShield { get; set; }

        /// <summary>
        /// Remote repair armor configuration
        /// </summary>
        [JsonPropertyName("remote_repair_armor")]
        public RemoteRepairArmorConfig RemoteRepairArmor { get; set; }

        /// <summary>
        /// Salvage wreck configuration
        /// </summary>
        [JsonPropertyName("salvage_wreck")]
        public SalvageWreckConfig SalvageWreck { get; set; }

        /// <summary>
        /// Scan signature configuration
        /// </summary>
        [JsonPropertyName("scan_signature")]
        public ScanSignatureConfig ScanSignature { get; set; }

        /// <summary>
        /// Ship insurance configuration
        /// </summary>
        [JsonPropertyName("ship_insurance")]
        public ShipInsuranceConfig ShipInsurance { get; set; }

        /// <summary>
        /// Unknown configuration
        /// </summary>
        [JsonPropertyName("unknown")]
        public UnknownConfig Unknown { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project progress information
    /// </summary>
    public class ProjectProgress : ModelBase<ProjectProgress>
    {
        #region Properties

        /// <summary>
        /// Current progress
        /// </summary>
        [JsonPropertyName("current")]
        public long? Current { get; set; }

        /// <summary>
        /// Desired progress
        /// </summary>
        [JsonPropertyName("desired")]
        public long Desired { get; set; }

        /// <summary>
        /// Target progress value
        /// </summary>
        [Obsolete("Use Desired for compatibility date 2026-11-19 and later. Retained for older compatibility dates.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        /// <summary>
        /// Progress percentage
        /// </summary>
        [Obsolete("Not part of the ESI project progress schema. Retained for backwards compatibility.")]
        [JsonPropertyName("percentage")]
        public float? Percentage { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project contribution settings
    /// </summary>
    public class ProjectContribution : ModelBase<ProjectContribution>
    {
        #region Properties

        /// <summary>
        /// Limit on the contribution of the individual participant
        /// </summary>
        [JsonPropertyName("participation_limit")]
        public long? ParticipationLimit { get; set; }

        /// <summary>
        /// ISK reward per contribution
        /// </summary>
        [JsonPropertyName("reward_per_contribution")]
        public double? RewardPerContribution { get; set; }

        /// <summary>
        /// Limit on amount of contribution per submission
        /// </summary>
        [JsonPropertyName("submission_limit")]
        public long? SubmissionLimit { get; set; }

        /// <summary>
        /// Multiplier towards progress per contribution
        /// </summary>
        [JsonPropertyName("submission_multiplier")]
        public double? SubmissionMultiplier { get; set; }

        /// <summary>
        /// Whether contributions are allowed
        /// </summary>
        [Obsolete("Not part of the ESI project contribution schema. Retained for backwards compatibility.")]
        [JsonPropertyName("allowed")]
        public bool? Allowed { get; set; }

        /// <summary>
        /// Minimum contribution amount
        /// </summary>
        [Obsolete("Not part of the ESI project contribution schema. Retained for backwards compatibility.")]
        [JsonPropertyName("minimum")]
        public long? Minimum { get; set; }

        /// <summary>
        /// Maximum contribution amount
        /// </summary>
        [Obsolete("Not part of the ESI project contribution schema. Retained for backwards compatibility.")]
        [JsonPropertyName("maximum")]
        public long? Maximum { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Project reward information
    /// </summary>
    public class ProjectReward : ModelBase<ProjectReward>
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

        /// <summary>
        /// Reward amount
        /// </summary>
        [Obsolete("Use Initial/Remaining for compatibility date 2026-11-19 and later. Retained for older compatibility dates.")]
        [JsonPropertyName("amount")]
        public long? Amount { get; set; }

        /// <summary>
        /// Reward type ID
        /// </summary>
        [Obsolete("Not part of the ESI project reward schema. Retained for backwards compatibility.")]
        [JsonPropertyName("type_id")]
        public long? TypeId { get; set; }

        /// <summary>
        /// Reward description
        /// </summary>
        [Obsolete("Not part of the ESI project reward schema. Retained for backwards compatibility.")]
        [JsonPropertyName("description")]
        public string Description { get; set; }

        #endregion Properties
    }

    #region Configuration Types

    /// <summary>
    /// Matcher for an archetype
    /// </summary>
    public class ProjectArchetypeMatcher : ModelBase<ProjectArchetypeMatcher>
    {
        /// <summary>
        /// Archetype ID
        /// </summary>
        [JsonPropertyName("archetype_id")]
        public long? ArchetypeId { get; set; }
    }

    /// <summary>
    /// Matcher for a corporation
    /// </summary>
    public class ProjectCorporationMatcher : ModelBase<ProjectCorporationMatcher>
    {
        /// <summary>
        /// Corporation ID
        /// </summary>
        [JsonPropertyName("corporation_id")]
        public long? CorporationId { get; set; }
    }

    /// <summary>
    /// Matcher for a faction
    /// </summary>
    public class ProjectFactionMatcher : ModelBase<ProjectFactionMatcher>
    {
        /// <summary>
        /// Faction ID
        /// </summary>
        [JsonPropertyName("faction_id")]
        public long? FactionId { get; set; }
    }

    /// <summary>
    /// Matcher for a signature
    /// </summary>
    public class ProjectSignatureMatcher : ModelBase<ProjectSignatureMatcher>
    {
        /// <summary>
        /// Signature type ID
        /// </summary>
        [JsonPropertyName("signature_type_id")]
        public long? SignatureTypeId { get; set; }
    }

    /// <summary>
    /// Capture factional warfare complex configuration
    /// </summary>
    public class CaptureFwComplexConfig : ModelBase<CaptureFwComplexConfig>
    {
        #region Properties

        /// <summary>
        /// Archetype of complex
        /// </summary>
        [JsonPropertyName("archetypes")]
        public List<ProjectArchetypeMatcher> Archetypes { get; set; }

        /// <summary>
        /// Faction to capture for
        /// </summary>
        [JsonPropertyName("factions")]
        public List<ProjectFactionMatcher> Factions { get; set; }

        /// <summary>
        /// Location of complex
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Target number of captures
        /// </summary>
        [Obsolete("Not part of the ESI capture_fw_complex configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Damage ship configuration
    /// </summary>
    public class DamageShipConfig : ModelBase<DamageShipConfig>
    {
        #region Properties

        /// <summary>
        /// Identity of capsuleer
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of capsuleer's ship
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Ship-type of capsuleer's ship
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target damage amount
        /// </summary>
        [Obsolete("Not part of the ESI damage_ship configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Defend factional warfare complex configuration
    /// </summary>
    public class DefendFwComplexConfig : ModelBase<DefendFwComplexConfig>
    {
        #region Properties

        /// <summary>
        /// Archetype of complex
        /// </summary>
        [JsonPropertyName("archetypes")]
        public List<ProjectArchetypeMatcher> Archetypes { get; set; }

        /// <summary>
        /// Faction to defend for
        /// </summary>
        [JsonPropertyName("factions")]
        public List<ProjectFactionMatcher> Factions { get; set; }

        /// <summary>
        /// Location of complex
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Target number of defenses
        /// </summary>
        [Obsolete("Not part of the ESI defend_fw_complex configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Deliver item configuration
    /// </summary>
    public class DeliverItemConfig : ModelBase<DeliverItemConfig>
    {
        #region Properties

        /// <summary>
        /// Docking location to deliver to
        /// </summary>
        [JsonPropertyName("docking_locations")]
        public List<object> DockingLocations { get; set; }

        /// <summary>
        /// Item to deliver
        /// </summary>
        [JsonPropertyName("items")]
        public List<object> Items { get; set; }

        /// <summary>
        /// Office to deliver to
        /// </summary>
        [JsonPropertyName("office_id")]
        public long? OfficeId { get; set; }

        /// <summary>
        /// Item type ID to deliver
        /// </summary>
        [Obsolete("Not part of the ESI deliver_item configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("type_id")]
        public long? TypeId { get; set; }

        /// <summary>
        /// Target quantity to deliver
        /// </summary>
        [Obsolete("Not part of the ESI deliver_item configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Destroy NPC configuration
    /// </summary>
    public class DestroyNpcConfig : ModelBase<DestroyNpcConfig>
    {
        #region Properties

        /// <summary>
        /// Location of non-capsuleer
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Target number of NPCs to destroy
        /// </summary>
        [Obsolete("Not part of the ESI destroy_npc configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Destroy ship configuration
    /// </summary>
    public class DestroyShipConfig : ModelBase<DestroyShipConfig>
    {
        #region Properties

        /// <summary>
        /// Identity of capsuleer
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of capsuleer's ship
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Ship-type of capsuleer's ship
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target number of ships to destroy
        /// </summary>
        [Obsolete("Not part of the ESI destroy_ship configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Earn loyalty point configuration
    /// </summary>
    public class EarnLoyaltyPointConfig : ModelBase<EarnLoyaltyPointConfig>
    {
        #region Properties

        /// <summary>
        /// Corporation issuing loyalty points
        /// </summary>
        [JsonPropertyName("corporations")]
        public List<ProjectCorporationMatcher> Corporations { get; set; }

        /// <summary>
        /// Corporation ID for loyalty points
        /// </summary>
        [Obsolete("Not part of the ESI earn_loyalty_point configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("corporation_id")]
        public long? CorporationId { get; set; }

        /// <summary>
        /// Target loyalty points to earn
        /// </summary>
        [Obsolete("Not part of the ESI earn_loyalty_point configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Lost ship configuration
    /// </summary>
    public class LostShipConfig : ModelBase<LostShipConfig>
    {
        #region Properties

        /// <summary>
        /// Identity of killer
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of lost ship
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Ship-type of lost ship
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target number of ships lost
        /// </summary>
        [Obsolete("Not part of the ESI lost_ship configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Manual contribution configuration
    /// </summary>
    public class ManualConfig : ModelBase<ManualConfig>
    {
        #region Properties

        /// <summary>
        /// Target amount for manual contribution
        /// </summary>
        [Obsolete("Not part of the ESI manual configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Manufacture item configuration
    /// </summary>
    public class ManufactureItemConfig : ModelBase<ManufactureItemConfig>
    {
        #region Properties

        /// <summary>
        /// Station / structure to manufacture in
        /// </summary>
        [JsonPropertyName("docking_locations")]
        public List<object> DockingLocations { get; set; }

        /// <summary>
        /// Item to manufacture
        /// </summary>
        [JsonPropertyName("items")]
        public List<object> Items { get; set; }

        /// <summary>
        /// Manufacture for
        /// </summary>
        [JsonPropertyName("owner")]
        public string Owner { get; set; }

        /// <summary>
        /// Item type ID to manufacture
        /// </summary>
        [Obsolete("Not part of the ESI manufacture_item configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("type_id")]
        public long? TypeId { get; set; }

        /// <summary>
        /// Target quantity to manufacture
        /// </summary>
        [Obsolete("Not part of the ESI manufacture_item configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Mine material configuration
    /// </summary>
    public class MineMaterialConfig : ModelBase<MineMaterialConfig>
    {
        #region Properties

        /// <summary>
        /// Location to mine
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Materials to mine
        /// </summary>
        [JsonPropertyName("materials")]
        public List<object> Materials { get; set; }

        /// <summary>
        /// Material type ID to mine
        /// </summary>
        [Obsolete("Not part of the ESI mine_material configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("type_id")]
        public long? TypeId { get; set; }

        /// <summary>
        /// Target quantity to mine
        /// </summary>
        [Obsolete("Not part of the ESI mine_material configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Remote boost shield configuration
    /// </summary>
    public class RemoteBoostShieldConfig : ModelBase<RemoteBoostShieldConfig>
    {
        #region Properties

        /// <summary>
        /// Identity of capsuleer to boost
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of capsuleer's ship to boost
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Ship-type of capsuleer's ship to boost
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target shield boost amount
        /// </summary>
        [Obsolete("Not part of the ESI remote_boost_shield configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Remote repair armor configuration
    /// </summary>
    public class RemoteRepairArmorConfig : ModelBase<RemoteRepairArmorConfig>
    {
        #region Properties

        /// <summary>
        /// Identity of capsuleer to repair
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of capsuleer's ship to repair
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Ship-type of capsuleer's ship to repair
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target armor repair amount
        /// </summary>
        [Obsolete("Not part of the ESI remote_repair_armor configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Salvage wreck configuration
    /// </summary>
    public class SalvageWreckConfig : ModelBase<SalvageWreckConfig>
    {
        #region Properties

        /// <summary>
        /// Location of wreck
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Target number of wrecks to salvage
        /// </summary>
        [Obsolete("Not part of the ESI salvage_wreck configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Scan signature configuration
    /// </summary>
    public class ScanSignatureConfig : ModelBase<ScanSignatureConfig>
    {
        #region Properties

        /// <summary>
        /// Locations of signatures
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Signatures to scan
        /// </summary>
        [JsonPropertyName("signatures")]
        public List<ProjectSignatureMatcher> Signatures { get; set; }

        /// <summary>
        /// Target number of signatures to scan
        /// </summary>
        [Obsolete("Not part of the ESI scan_signature configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Ship insurance configuration
    /// </summary>
    public class ShipInsuranceConfig : ModelBase<ShipInsuranceConfig>
    {
        #region Properties

        /// <summary>
        /// Conflict type
        /// </summary>
        [JsonPropertyName("conflict_type")]
        public string ConflictType { get; set; }

        /// <summary>
        /// Identity of killer
        /// </summary>
        [JsonPropertyName("identities")]
        public List<object> Identities { get; set; }

        /// <summary>
        /// Location of lost ship
        /// </summary>
        [JsonPropertyName("locations")]
        public List<object> Locations { get; set; }

        /// <summary>
        /// Reimburse implants
        /// </summary>
        [JsonPropertyName("reimburse_implants")]
        public bool ReimburseImplants { get; set; }

        /// <summary>
        /// Ship-type of lost ship
        /// </summary>
        [JsonPropertyName("ships")]
        public List<object> Ships { get; set; }

        /// <summary>
        /// Target insurance amount
        /// </summary>
        [Obsolete("Not part of the ESI ship_insurance configuration schema. Retained for backwards compatibility.")]
        [JsonPropertyName("target")]
        public long? Target { get; set; }

        #endregion Properties
    }

    /// <summary>
    /// Unknown configuration type
    /// </summary>
    public class UnknownConfig : ModelBase<UnknownConfig>
    {
        #region Properties

        /// <summary>
        /// Raw configuration data
        /// </summary>
        [JsonPropertyName("data")]
        public Dictionary<string, object> Data { get; set; }

        /// <summary>
        /// Configuration type
        /// </summary>
        [JsonPropertyName("type")]
        public string Type { get; set; }

        #endregion Properties
    }

    #endregion Configuration Types
}
