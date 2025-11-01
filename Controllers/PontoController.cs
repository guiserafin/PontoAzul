using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PontoAzul.DTO;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;
using PontoAzul.Services;

namespace PontoAzul.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PontoController(IPontoService pontoService) : ControllerBase
    {

        [HttpGet("pontos")]
        public IActionResult GetPontos(
            [FromQuery] DateTime initialDate,
            [FromQuery] DateTime finalDate,
            [FromQuery] int? userId = null)
        {
            if (initialDate == default || finalDate == default)
                return BadRequest("As datas inicial e final são obrigatórias.");

            if (finalDate < initialDate)
                return BadRequest("A data final não pode ser anterior à data inicial.");

            var pontos = pontoService.GetPontoByPeriod(initialDate, finalDate, userId);

            var res = new List<PontoPedingResponseDTO>();

            foreach (var ponto in pontos)
            {
                var obj = new PontoPedingResponseDTO
                {
                    Id = ponto.Id,
                    UserId = ponto.UserId,
                    Hour = ponto.Hour,
                    Justification = ponto.Justification!,
                    Situation = ponto.Situation.ToString(),
                    UserEmail = ponto.User.Email,
                    UserName = ponto.User.Name
                };
                res.Add(obj);
            }
            
            return Ok(res);
        }

        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Ponto>> GetByIdAsync(int id)
        {
            var ponto = await pontoService.GetByIdAsync(id);
            return Ok(ponto);
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingAsync()
        {
            var pontos = await pontoService.GetPendingAsync();

            var res = new List<PontoPedingResponseDTO>();

            foreach (var ponto in pontos)
            {
                var obj = new PontoPedingResponseDTO
                {
                    Id = ponto.Id,
                    UserId = ponto.UserId,
                    Hour = ponto.Hour,
                    Justification = ponto.Justification!,
                    Situation = ponto.Situation.ToString(),
                    UserEmail = ponto.User.Email,
                    UserName = ponto.User.Name
                };
                res.Add(obj);
            }
            
            return Ok(res);
        }
        
        [HttpGet("/user/{userId:int}")]
        public async Task<ActionResult<List<PontoResponseDTO>>> GetByUserIdAsync(int userId)
        {
            var pontos = await pontoService.GetByUserIdAsync(userId);
            
            var res = new  List<PontoResponseDTO>();
            foreach (var ponto in pontos)
            {
                var obj = new PontoResponseDTO
                {
                    Id = ponto.Id,
                    Hour = ponto.Hour,
                    Justification = ponto.Justification,
                    Situation = ponto.Situation.ToString(),
                    UserId = ponto.UserId
                };
                res.Add(obj);
            }
                
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] RegisterPontoDTO dto)
        {
            var ponto = await pontoService.RegisterPontoAsync(dto.UserId, dto.Justification);

            var response = new PontoResponseDTO
            {
                Id = ponto.Id,
                Hour = ponto.Hour,
                Justification = ponto.Justification,
                Situation = ponto.Situation.ToString(),
                UserId = ponto.UserId
            };

            return Ok(response);
        }

        [HttpPost("adjust")]
        public async Task<IActionResult> PostAdjustAsync([FromBody] AdjustPontoDTO dto)
        {
            await pontoService.AdjustPontoAsync(dto.UserId, dto.Timestamp, dto.Justification);
            return Ok();
        }

        [HttpPatch("status")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> UpdateSituation([FromBody] UpdatePontoSituationDTO dto)
        {
            await pontoService.UpdateStatusAsync(dto);
            
            return NoContent();
        }
    }
}
