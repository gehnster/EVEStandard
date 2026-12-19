using EVEStandard.Enumerations;
using EVEStandard.Models;
using EVEStandard.Models.API;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EVEStandard.API
{
    /// <summary>
    /// Paragon Hub API
    /// </summary>
    /// <seealso cref="EVEStandard.API.APIBase" />
    public class ParagonHub : APIBase
    {
        private readonly ILogger logger = LibraryLogging.CreateLogger<ParagonHub>();

        internal ParagonHub(string dataSource, CompatibilityDate compatibilityDate) : base(dataSource, compatibilityDate)
        {
        }

        /// <summary>
        /// List the SKINR listings a character has posted on the Paragon Hub.
        /// <para>GET /characters/{character_id}/paragon-hub/skinr/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character's Paragon Hub SKINR listings.</returns>
        public async Task<ESIModelDTO<CharactersParagonHubSkinr>> GetCharactersParagonHubSkinrAsync(AuthDTO auth, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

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

            var responseModel = await GetAsync($"/characters/{auth.CharacterId}/paragon-hub/skinr/", auth, ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetCharactersParagonHubSkinrAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CharactersParagonHubSkinr>(responseModel);
        }

        /// <summary>
        /// Browse the SKINR listings publicly available on the Paragon Hub.
        /// <para>GET /paragon-hub/skinr/</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the public Paragon Hub SKINR listings.</returns>
        public async Task<ESIModelDTO<ParagonHubSkinr>> GetParagonHubSkinrAsync(string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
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

            var responseModel = await GetAsync("/paragon-hub/skinr/", ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetParagonHubSkinrAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<ParagonHubSkinr>(responseModel);
        }

        /// <summary>
        /// Browse the SKINR listings on the Paragon Hub that are visible to the given alliance.
        /// <para>GET /paragon-hub/skinr/alliances/{alliance_id}/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="allianceId">The ID of the alliance the listings are targeted at.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the alliance-targeted Paragon Hub SKINR listings.</returns>
        public async Task<ESIModelDTO<ParagonHubSkinrAlliances>> GetParagonHubSkinrAlliancesAsync(AuthDTO auth, long allianceId, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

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

            var responseModel = await GetAsync($"/paragon-hub/skinr/alliances/{allianceId}/", auth, ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetParagonHubSkinrAlliancesAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<ParagonHubSkinrAlliances>(responseModel);
        }

        /// <summary>
        /// Browse the SKINR listings on the Paragon Hub that are visible to the given character.
        /// <para>GET /paragon-hub/skinr/characters/{character_id}/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="characterId">The ID of the character the listings are targeted at.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character-targeted Paragon Hub SKINR listings.</returns>
        public async Task<ESIModelDTO<ParagonHubSkinrCharacters>> GetParagonHubSkinrCharactersAsync(AuthDTO auth, long characterId, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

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

            var responseModel = await GetAsync($"/paragon-hub/skinr/characters/{characterId}/", auth, ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetParagonHubSkinrCharactersAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<ParagonHubSkinrCharacters>(responseModel);
        }

        /// <summary>
        /// Browse the SKINR listings on the Paragon Hub that are visible to the given corporation.
        /// <para>GET /paragon-hub/skinr/corporations/{corporation_id}/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// <para>This endpoint uses cursor-based pagination.</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="corporationId">The ID of the corporation the listings are targeted at.</param>
        /// <param name="after">Return records from after this cursor (mutual exclusive with 'before'). '0' to start from the beginning.</param>
        /// <param name="before">Return records from before this cursor (mutual exclusive with 'after'). '0' to start from the end.</param>
        /// <param name="limit">The amount of records to retrieve per request.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the corporation-targeted Paragon Hub SKINR listings.</returns>
        public async Task<ESIModelDTO<ParagonHubSkinrCorporations>> GetParagonHubSkinrCorporationsAsync(AuthDTO auth, long corporationId, string after = null, string before = null, int limit = 10, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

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

            var responseModel = await GetAsync($"/paragon-hub/skinr/corporations/{corporationId}/", auth, ifNoneMatch, queryParameters);

            CheckResponse(nameof(GetParagonHubSkinrCorporationsAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<ParagonHubSkinrCorporations>(responseModel);
        }
    }
}
