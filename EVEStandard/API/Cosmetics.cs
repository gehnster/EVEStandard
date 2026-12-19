using EVEStandard.Enumerations;
using EVEStandard.Models;
using EVEStandard.Models.API;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EVEStandard.API
{
    /// <summary>
    /// Cosmetics API
    /// </summary>
    /// <seealso cref="EVEStandard.API.APIBase" />
    public class Cosmetics : APIBase
    {
        private readonly ILogger logger = LibraryLogging.CreateLogger<Cosmetics>();

        internal Cosmetics(string dataSource, CompatibilityDate compatibilityDate) : base(dataSource, compatibilityDate)
        {
        }

        /// <summary>
        /// Listing of all SKINR licenses you own.
        /// <para>GET /characters/{character_id}/cosmetics/skinr/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character's SKINR licenses.</returns>
        public async Task<ESIModelDTO<CharactersCosmeticsSkinr>> GetCharactersCosmeticsSkinrAsync(AuthDTO auth, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

            var responseModel = await GetAsync($"/characters/{auth.CharacterId}/cosmetics/skinr/", auth, ifNoneMatch);

            CheckResponse(nameof(GetCharactersCosmeticsSkinrAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CharactersCosmeticsSkinr>(responseModel);
        }

        /// <summary>
        /// Listing of all SKINR component licenses you own.
        /// <para>GET /characters/{character_id}/cosmetics/skinr/components/</para>
        /// <para>Requires scope: esi.cosmetic.char:read</para>
        /// </summary>
        /// <param name="auth">The <see cref="AuthDTO"/> object.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the character's SKINR component licenses.</returns>
        public async Task<ESIModelDTO<CharactersCosmeticsSkinrComponents>> GetCharactersCosmeticsSkinrComponentsAsync(AuthDTO auth, string ifNoneMatch = null)
        {
            CheckAuth(auth, Scopes.ESI_COSMETIC_CHAR_READ);

            var responseModel = await GetAsync($"/characters/{auth.CharacterId}/cosmetics/skinr/components/", auth, ifNoneMatch);

            CheckResponse(nameof(GetCharactersCosmeticsSkinrComponentsAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CharactersCosmeticsSkinrComponents>(responseModel);
        }

        /// <summary>
        /// All attributes of a SKINR license.
        /// <para>GET /cosmetics/skinr/{skinr_id}/</para>
        /// </summary>
        /// <param name="skinrId">SKINR identifier.</param>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the SKINR attributes.</returns>
        public async Task<ESIModelDTO<CosmeticsSkinr>> GetCosmeticsSkinrAsync(string skinrId, string ifNoneMatch = null)
        {
            var responseModel = await GetAsync($"/cosmetics/skinr/{skinrId}/", ifNoneMatch);

            CheckResponse(nameof(GetCosmeticsSkinrAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<CosmeticsSkinr>(responseModel);
        }
    }
}
