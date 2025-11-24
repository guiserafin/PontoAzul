using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PontoAzul.DTO;
using PontoAzul.Models;
using PontoAzul.Models.Interfaces;

namespace PontoAzul.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UserController(IUserService userService) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public ActionResult<List<UserResponseDTO>> GetAllAsync()
    {
        var users = userService.GetAll();

        var res = new List<UserResponseDTO>();

        foreach (var user in users)
        {
            var obj = new UserResponseDTO
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                Active = user.Active,
            };
            res.Add(obj);
        }

        return Ok(res);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDTO>> GetByIdAsync(int id)
    {
        var user = await userService.GetById(id);

        if (user is null)
        {
            return NotFound();
        }

        var res = new UserResponseDTO
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role.ToString(),
            Active = user.Active
        };

        return Ok(res);
    }

    [HttpPatch]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult> UpdateUserAsync([FromBody] UserStatusDTO user)
    {
        await userService.ToggleActive(user.Id);
        return Ok();
    }

    [HttpPatch("update-password")]
    public async Task<ActionResult> UpdatePasswordAsync([FromBody] UserPasswordDTO user)
    {
        await userService.UpdatePassword(user.UserId, user.NewPassword);
        return Ok();
    }
}