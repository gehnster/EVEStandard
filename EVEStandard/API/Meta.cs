using EVEStandard.Enumerations;
using EVEStandard.Models.API;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace EVEStandard.API
{
    public class Meta : APIBase
    {
        private readonly ILogger logger = LibraryLogging.CreateLogger<Meta>();

        internal Meta(string dataSource, CompatibilityDate compatibilityDate) : base(dataSource, compatibilityDate)
        {
        }

        /// <summary>
        /// Get the changelog of this API.
        /// <para>GET /meta/changelog/</para>
        /// </summary>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the changelog.</returns>
        public async Task<ESIModelDTO<Models.Changelog>> GetChangelogAsync(string ifNoneMatch = null)
        {
            var responseModel = await GetAsync("/meta/changelog/", ifNoneMatch);

            CheckResponse(nameof(GetChangelogAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<Models.Changelog>(responseModel);
        }

        /// <summary>
        /// Get a list of compatibility dates.
        /// <para>GET /meta/compatibility-dates/</para>
        /// </summary>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the compatibility dates.</returns>
        public async Task<ESIModelDTO<Models.CompatibilityDates>> GetCompatibilityDatesAsync(string ifNoneMatch = null)
        {
            var responseModel = await GetAsync("/meta/compatibility-dates/", ifNoneMatch);

            CheckResponse(nameof(GetCompatibilityDatesAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<Models.CompatibilityDates>(responseModel);
        }

        /// <summary>
        /// Get the name of ESI.
        /// <para>GET /meta/name/</para>
        /// </summary>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the name of ESI and its history.</returns>
        public async Task<ESIModelDTO<Models.MetaName>> GetNameAsync(string ifNoneMatch = null)
        {
            var responseModel = await GetAsync("/meta/name/", ifNoneMatch);

            CheckResponse(nameof(GetNameAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<Models.MetaName>(responseModel);
        }

        /// <summary>
        /// Get the health status of each API route.
        /// <para>GET /meta/status/</para>
        /// </summary>
        /// <param name="ifNoneMatch">ETag from a previous request. A 304 will be returned if this matches the current ETag.</param>
        /// <returns><see cref="ESIModelDTO{T}"/> containing the health status of each API route.</returns>
        public async Task<ESIModelDTO<Models.MetaStatus>> GetStatusAsync(string ifNoneMatch = null)
        {
            var responseModel = await GetAsync("/meta/status/", ifNoneMatch);

            CheckResponse(nameof(GetStatusAsync), responseModel.Error, responseModel.Message, responseModel.LegacyWarning, logger);

            return ReturnModelDTO<Models.MetaStatus>(responseModel);
        }
    }
}
