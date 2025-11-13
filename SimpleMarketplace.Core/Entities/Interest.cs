using System;

namespace SimpleMarketplace.Core.Entities
{
    public class Interest
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string BuyerId { get; set; } = "";
        public DateTime ExpressedAt { get; set; } = DateTime.UtcNow;

        public Item? Item { get; set; }
    }
}
