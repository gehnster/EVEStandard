using EVEStandard.Enumerations;
using EVEStandard.Models;
using EVEStandard.Models.API;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EVEStandard.API
{
    /// <summary>
    /// Military Campaigns API
    /// </summary>
    /// <seealso cref="EVEStandard.API.APIBase" />
    public class MilitaryCampaigns : APIBase
    {
        private readonly ILogger logger = LibraryLogging.CreateLogger<MilitaryCampaigns>();

        internal MilitaryCampaigns(string dataSource, CompatibilityDate compatibilityDate) : base(dataSource, compatibilityDate)
        {
        }

        /// <summary>
        /// Listing of the military campaign objectives the character has participated in.
        /// <para>GET /characters/{character_id}/military-campaigns/objectives/</para>
        /// <para>Requires scope: esi.activity.char:read</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character's military campaign objective participation.</returns>
        public async Task<ESIModelDTO<CharactersMilitaryCampaignsObjectivesListing>> GetCharactersMilitaryCampaignsObjectivesListingAsync(AuthDTO auth, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_ACTIVITY_CHAR_READ);

            var queryParameters = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(before))
            {
                queryParameters.Add("before", before);
            }

            if (!string.IsNullOrEmpty(after))
            {
                queryParameters.Add("after", after);
            }

            if (limit > 0)
            {
                queryParameters.Add("limit", limit.ToString());
            }

            var responseModel = await GetAsync($"/characters/{auth.CharacterId}/military-campaigns/objectives/", auth, ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetCharactersMilitaryCampaignsObjectivesListingAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CharactersMilitaryCampaignsObjectivesListing>(responseModel);
        }

        /// <summary>
        /// Show your participation in a military campaign objective.
        /// <para>GET /characters/{character_id}/military-campaigns/objectives/{objective_id}/</para>
        /// <para>Requires scope: esi.activity.char:read</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="objectiveId">The ID of the objective.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character's participation in the objective.</returns>
        public async Task<ESIModelDTO<CharactersMilitaryCampaignsObjectivesParticipation>> GetCharactersMilitaryCampaignsObjectivesParticipationAsync(AuthDTO auth, string objectiveId, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_ACTIVITY_CHAR_READ);

            var responseModel = await GetAsync($"/characters/{auth.CharacterId}/military-campaigns/objectives/{objectiveId}/", auth, ifNoneMatch);

            CheckResponse(nameof(GetCharactersMilitaryCampaignsObjectivesParticipationAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CharactersMilitaryCampaignsObjectivesParticipation>(responseModel);
        }

        /// <summary>
        /// Listing of all active military campaigns.
        /// <para>GET /military-campaigns/</para>
        /// </summary>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the list of military campaigns.</returns>
        public async Task<ESIModelDTO<MilitaryCampaignsListing>> GetMilitaryCampaignsListingAsync(string ifNoneMatch = null)
        {
            var responseModel = await GetAsync("/military-campaigns/", ifNoneMatch);

            CheckResponse(nameof(GetMilitaryCampaignsListingAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<MilitaryCampaignsListing>(responseModel);
        }

        /// <summary>
        /// Get the details of a military campaign.
        /// <para>GET /military-campaigns/{campaign_id}/</para>
        /// </summary>
        /// <param name="campaignId">The ID of the military campaign.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the military campaign details.</returns>
        public async Task<ESIModelDTO<MilitaryCampaignsDetail>> GetMilitaryCampaignsDetailAsync(string campaignId, string ifNoneMatch = null)
        {
            var responseModel = await GetAsync($"/military-campaigns/{campaignId}/", ifNoneMatch);

            CheckResponse(nameof(GetMilitaryCampaignsDetailAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<MilitaryCampaignsDetail>(responseModel);
        }

        /// <summary>
        /// Listing of all active, completed or expired objectives of a military campaign.
        /// <para>GET /military-campaigns/{campaign_id}/objectives/</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="campaignId">The ID of the military campaign.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the military campaign objectives.</returns>
        public async Task<ESIModelDTO<MilitaryCampaignsObjectivesListing>> GetMilitaryCampaignsObjectivesListingAsync(string campaignId, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            var queryParameters = new Dictionary<string, string>();

            if (!string.IsNullOrEmpty(before))
            {
                queryParameters.Add("before", before);
            }

            if (!string.IsNullOrEmpty(after))
            {
                queryParameters.Add("after", after);
            }

            if (limit > 0)
            {
                queryParameters.Add("limit", limit.ToString());
            }

            var responseModel = await GetAsync($"/military-campaigns/{campaignId}/objectives/", ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetMilitaryCampaignsObjectivesListingAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<MilitaryCampaignsObjectivesListing>(responseModel);
        }

        /// <summary>
        /// Get the details of an objective of a military campaign.
        /// <para>GET /military-campaigns/{campaign_id}/objectives/{objective_id}/</para>
        /// </summary>
        /// <param name="campaignId">The ID of the military campaign.</param>
        /// <param name="objectiveId">The ID of the objective.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the military campaign objective details.</returns>
        public async Task<ESIModelDTO<MilitaryCampaignsObjectivesDetail>> GetMilitaryCampaignsObjectivesDetailAsync(string campaignId, string objectiveId, string ifNoneMatch = null)
        {
            var responseModel = await GetAsync($"/military-campaigns/{campaignId}/objectives/{objectiveId}/", ifNoneMatch);

            CheckResponse(nameof(GetMilitaryCampaignsObjectivesDetailAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<MilitaryCampaignsObjectivesDetail>(responseModel);
        }
    }
}
