using TestDotnetAPI.Models;

namespace TestDotnetAPI.Services;

public interface ICharacterService
{
    Task<List<CharactersDTO>> GetAllAsync();
    Task<CharactersDTO?> GetByIdAsync(int id);
    Task<Character> AddAsync(Character character);
    Task<bool> UpdateAsync(int id, Character character);
    Task<bool> DeleteAsync(int id);
}