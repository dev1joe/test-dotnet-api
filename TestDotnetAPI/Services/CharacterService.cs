using TestDotnetAPI.Models;

namespace TestDotnetAPI.Services;

public class CharacterService : ICharacterService
{
    private static readonly List<Character> characters = new List<Character>
    {
        new Character { id = 1, name="Kratos", game="God of War Ragnarok", role="Hero" },
        new Character { id = 2, name="Atreus", game="God of War Ragnarok", role="Hero" },
        new Character { id = 3, name="Odin", game="God of War Ragnarok", role="villan" },
    };
    
    public async Task<List<Character>> GetAllAsync()
    {
        return await Task.FromResult(characters);
    }

    public async Task<Character?> GetByIdAsync(int id)
    {
        var result = characters.FirstOrDefault(c => c.id == id);
        return await Task.FromResult(result);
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