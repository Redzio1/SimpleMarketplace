using Microsoft.EntityFrameworkCore;
using SimpleMarketplace.Core.Entities;
using SimpleMarketplace.Core.Interfaces;
using SimpleMarketplace.Infrastructure;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SimpleMarketplace.Services
{
    public class ItemService : IItemService
    {
        private readonly MarketplaceDbContext _db;
        public ItemService(MarketplaceDbContext db) => _db = db;

        public async Task<Item> CreateItemAsync(Item item)
        {
            _db.Items.Add(item);
            await _db.SaveChangesAsync();
            return item;
        }

        public async Task<Item?> GetItemAsync(int id)
        {
            return await _db.Items.Include(i => i.Interests).FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<List<Item>> GetAllItemsAsync()
        {
            return await _db.Items.Include(i => i.Interests).OrderByDescending(i => i.PostedAt).ToListAsync();
        }

        public async Task ExpressInterestAsync(int itemId, string buyerId)
        {
            var exists = await _db.Interests.AnyAsync(x => x.ItemId == itemId && x.BuyerId == buyerId);
            if (!exists)
            {
                _db.Interests.Add(new Interest { ItemId = itemId, BuyerId = buyerId });
                await _db.SaveChangesAsync();
            }
        }

        public async Task<List<Interest>> GetInterestsForItemAsync(int itemId)
        {
            return await _db.Interests.Where(i => i.ItemId == itemId).ToListAsync();
        }
    }
}
