using Microsoft.AspNetCore.Mvc;
using SimpleMarketplace.Core.Interfaces;
using SimpleMarketplace.Core.Entities;
using System.Threading.Tasks;

namespace SimpleMarketplace.Web.Controllers
{
    public class ItemsController : Controller
    {
        private readonly IItemService _items;
        private string CurrentUserId => "demo-buyer"; // temporary placeholder

        public ItemsController(IItemService items) => _items = items;

        public async Task<IActionResult> Index()
        {
            var list = await _items.GetAllItemsAsync();
            return View(list);
        }

        public async Task<IActionResult> Details(int id)
        {
            var item = await _items.GetItemAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item model)
        {
            if (!ModelState.IsValid) return View(model);
            model.SellerId = "seller-demo";
            await _items.CreateItemAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ExpressInterest(int id)
        {
            await _items.ExpressInterestAsync(id, CurrentUserId);
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
