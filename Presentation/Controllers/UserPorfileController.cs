using Microsoft.AspNetCore.Mvc;
using Application.ingoing;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserPorfileController : ControllerBase
{
    private readonly IUserPorfileUseCase _useCase;
    public UserPorfileController(IUserPorfileUseCase useCase)
    {
        _useCase = useCase;
    }
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(UserPorfile entity)
    {
        var result = await _useCase.CreateAsync(entity);
        return Ok(result);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _useCase.GetByIdAsync(id);
        return result == null ? NotFound() : Ok(result);
    }
    [HttpGet]
    [Authorize]

    public async Task<IActionResult> GetAll()
    {
        var result = await _useCase.GetAllAsync();
        return Ok(result);
    }
    [HttpPut]
    [Authorize]
    public async Task<IActionResult> Update(UserPorfile entity)
    {
        var result = await _useCase.UpdateAsync(entity);
        return Ok(result);
    }
    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id)
    {
        var success = await _useCase.DeleteAsync(id);
        return success ? Ok() : NotFound();
    }
}