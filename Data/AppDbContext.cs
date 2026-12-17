using ListaDesejo.Models;
using Microsoft.EntityFrameworkCore;

namespace ListaDesejo.Data;

public class AppDbContext : DbContext
{

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        Console.WriteLine("AppDbContext criado com sucesso!");   
    }
    public DbSet<JogoDesejado> JogosDesejados { get; set; }
    
}
