using Microsoft.EntityFrameworkCore;
using Osni_CRUD.Models;

namespace Osni_CRUD.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<AluguerModel> Alugueres { get; set; }
}
