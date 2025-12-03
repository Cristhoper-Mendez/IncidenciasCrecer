using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IncidenciasCrecer.Entidades.Modelos;

namespace IncidenciasCrecer.Datos.Persistencia
{
    public class IncidenciasCrecerDbContext : DbContext
    {
        public IncidenciasCrecerDbContext(DbContextOptions<IncidenciasCrecerDbContext> options)
            : base(options)
        {
        }

        public DbSet<Incidencia> Incidencia { get; set; }
        public DbSet<Severidades> Severidades { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Estados> Estados { get; set; }
    }
}
