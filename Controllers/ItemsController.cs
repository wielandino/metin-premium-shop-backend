using metin_premium_shop_backend.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace metin_premium_shop_backend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;
        public ItemsController(IItemService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());
    }
}
