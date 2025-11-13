using System.Collections.Generic;
using System.Threading.Tasks;
using SimpleMarketplace.Core.Entities;

namespace SimpleMarketplace.Core.Interfaces
{
    public interface IItemService
    {
        Task<Item> CreateItemAsync(Item item);
        Task<Item?> GetItemAsync(int id);
        Task<List<Item>> GetAllItemsAsync();
        Task ExpressInterestAsync(int itemId, string buyerId);
        Task<List<Interest>> GetInterestsForItemAsync(int itemId);
    }
}
