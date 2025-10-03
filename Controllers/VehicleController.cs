using Microsoft.AspNetCore.Mvc;
using CarRentalApi.Data;

namespace CarRentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        private readonly VehicleRepository _repo;

        public VehiclesController(IConfiguration config)
        {
            _repo = new VehicleRepository(config);
        }

        [HttpGet]
        public IActionResult GetByType([FromQuery] string type)
        {
            if (string.IsNullOrEmpty(type)) return BadRequest("type is required");
            var list = _repo.GetVehiclesByType(type);
            return Ok(list);
        }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            return Ok(_repo.GetAllVehicles());
        }

        [HttpGet("{id}/rent")]
        public IActionResult GetRent(int id)
        {
            return Ok(_repo.GetRentPerDay(id));
        }
    }
}
