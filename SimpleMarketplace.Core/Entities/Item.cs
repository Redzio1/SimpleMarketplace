using System;
using System.Collections.Generic;

namespace SimpleMarketplace.Core.Entities
{
    public class Item
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal Price { get; set; }
        public string SellerId { get; set; } = "";
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        public List<Interest> Interests { get; set; } = new();
    }
}
