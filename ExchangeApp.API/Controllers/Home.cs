using ExchangeApp.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ExchangeApp.API.Controllers
{
    [ApiController]
    public class Home : ControllerBase
    {
        private readonly AdvertService _service;
        public Home(AdvertService service) { 
            _service = service;
        }

        [HttpGet("adverts")]
        public IActionResult GetAll()
        {
            _service.GetAll();
            return Ok();
        }
    }
}
