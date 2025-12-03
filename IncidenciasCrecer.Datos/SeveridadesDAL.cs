using IncidenciasCrecer.Datos.Persistencia;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IncidenciasCrecer.Entidades.Modelos;
using Microsoft.EntityFrameworkCore;

namespace IncidenciasCrecer.Datos
{
    public class SeveridadesDAL
    {
        private readonly IncidenciasCrecerDbContext _db;

        public SeveridadesDAL(IncidenciasCrecerDbContext db)
        {
            _db = db;
        }

        public async Task<List<Severidades>> ObtenerSeveridades()
        {
            return await _db.Severidades.ToListAsync();
        }
    }
}
