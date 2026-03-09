using Microsoft.EntityFrameworkCore;
using Pruebagrupo22.Models;
namespace Pruebagrupo22.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
        }
        public DbSet<TareaEntity> Tareas { get; set; }
    
    }
}

