using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PontoAzul.DTO;
using PontoAzul.Models.Interfaces;
using PontoAzul.Services;

namespace PontoAzul.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PontoController(IPontoService pontoService) : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { Message = "PontoAzul API is running!" });
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] RegisterPontoDTO dto)
        {
            var ponto = await pontoService.RegisterPontoAsync(dto.UserId, dto.Justification);

            return Ok(ponto);
        }
    }
}
