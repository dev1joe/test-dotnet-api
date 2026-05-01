using Microsoft.EntityFrameworkCore;
using TestDotnetAPI.Models;

namespace TestDotnetAPI.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // here we register tables
    public DbSet<Character> Characters { get; set; }
}