namespace Sah.SutBuilder.InventoryService.Services.Marketing
{
    /// <summary>
    /// The marketing service.
    /// </summary>
    public class MarketingService : IMarketingService
    {
        /// <inheritdoc />
        public Task<SocialMediaRankings> GetSocialMediaRankingsAsync(Guid productId)
        {
            // This method is intentionally unfinished since the focus of this repo is the test
            // structure, and to also show how testing concrete dependencies can be impossible.
            throw new NotImplementedException();
        }
    }
}
