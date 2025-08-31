using Inmobiliariam.Application.Dtos;
using Inmobiliariam.Application.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Inmobiliariam.ApiM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OwnersController : ControllerBase
    {
        private readonly OwnerService _ownerService;

        public OwnersController(OwnerService ownerService)
        {
            _ownerService = ownerService;
        }

        /// <summary>
        /// Lista todos los owners
        /// </summary>
        [HttpGet(Name = "Get")]
        public async Task<IActionResult> Get()
        {
            var owners = await _ownerService.GetOwnersAsync();
            return Ok(owners);
        }


        /// <summary>
        /// Crea un nuevo owner
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] OwnerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _ownerService.AddOwnerAsync(dto);
            return Ok();
        }
    }
}
