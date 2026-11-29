namespace Sah.SutBuilder.InventoryService.Services.Marketing
{
    /// <summary>
    /// The current social media rankings for a specified product.
    /// 
    /// DataAnnotation attributes omitted for brevity.
    /// </summary>
    public class SocialMediaRankings
    {
        /// <summary>
        /// The ID of this particular rankings.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The ID of the desired product.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// The Instagram rating from 0 to 1.
        /// </summary>
        public double Instagram { get; set; }

        /// <summary>
        /// The TikTok rating from 0 to 1.
        /// </summary>
        public double TikTok { get; set; }

        /// <summary>
        /// The X rating from 0 to 1.
        /// </summary>
        public double X { get; set; }
    }
}