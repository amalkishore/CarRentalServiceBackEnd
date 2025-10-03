using Microsoft.AspNetCore.Mvc;
using CarRentalApi.Data;
using CarRentalApi.Models;

namespace CarRentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly VehicleRepository _repo;

        public RegisterController(IConfiguration config)
        {
            _repo = new VehicleRepository(config);
        }

        [HttpPost]
        public IActionResult Post([FromBody] RegisterRequest req)
        {
            if (req == null) return BadRequest("Invalid payload");
            if (req.NumberOfVehicles < 1 || req.NumberOfVehicles > 999)
                return BadRequest("Invalid number of vehicles");

            var id = _repo.InsertVehicleInfo(req.VehicleID, req.NumberOfVehicles);
            return Ok(new { RegisterID = id });
        }
    }
}
