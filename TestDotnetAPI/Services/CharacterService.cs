using Microsoft.EntityFrameworkCore;
using TestDotnetAPI.Data;
using TestDotnetAPI.Models;

namespace TestDotnetAPI.Services;

public class CharacterService(AppDbContext context) : ICharacterService
{
    private static readonly List<Character> characters = new List<Character>
    {
        new Character { id = 1, name="Kratos", game="God of War Ragnarok", role="Hero" },
        new Character { id = 2, name="Atreus", game="God of War Ragnarok", role="Hero" },
        new Character { id = 3, name="Odin", game="God of War Ragnarok", role="villan" },
    };
    
    public async Task<List<CharactersDTO>> GetAllAsync()
    {
        return await context.Characters.Select(c => new CharactersDTO
        {
            id = c.id,
            name = c.name,
            game = c.game,
            role = c.role
        }).ToListAsync();
    }

    public async Task<CharactersDTO?> GetByIdAsync(int id)
    {
        var result = await context.Characters.FindAsync(id);

        if (result is null) return null;
        
        var dto = new CharactersDTO {
            id = result.id,
            name = result.name,
            game = result.game,
            role = result.role
        };
        return dto;
    }

    public Task<Character> AddAsync(Character character)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(int id, Character character)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}