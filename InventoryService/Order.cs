namespace Sah.SutBuilder.InventoryService
{
    /// <summary>
    /// An order for a specified product.
    /// 
    /// DataAnnotation attributes omitted for brevity.
    /// </summary>
    public class Order
    {
        /// <summary>
        /// The ID of the order.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The ID of the product.
        /// </summary>
        public Guid ProductId { get; set; }

        /// <summary>
        /// The number of units of the product.
        /// </summary>
        public int Amount { get; set; }
    }
}
