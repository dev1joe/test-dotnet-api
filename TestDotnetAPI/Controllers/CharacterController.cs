using Microsoft.AspNetCore.Mvc;
using TestDotnetAPI.Models;
using TestDotnetAPI.Services;

namespace TestDotnetAPI.Controllers;

    [ApiController]
    [Route("api/[controller]")]
    public class CharacterController(ICharacterService service) : ControllerBase
{
    // can use constructor for dependency injection but will use "Primary Constructor" since it was introduced with C# 13
    
    private static readonly List<Character> characters = new List<Character>
    {
        new Character { id = 1, name="Kratos", game="God of War Ragnarok", role="Hero" },
        new Character { id = 2, name="Atreus", game="God of War Ragnarok", role="Hero" },
        new Character { id = 3, name="Odin", game="God of War Ragnarok", role="villan" },
    };

    [HttpGet]
    public async Task<ActionResult<List<Character>>> Get()
    {
        return Ok(await service.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Character>> GetById(int id)
    {
        var result = service.GetByIdAsync(id);
        
        if (result is null)
        {
            return NotFound("Character with the given id not found");
        } 
        
        return Ok(result);
    }
}