using IncidenciasCrecer.Datos.Persistencia;
using IncidenciasCrecer.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidenciasCrecer.Datos
{
    public class IncidenciaDAL
    {
        private readonly IncidenciasCrecerDbContext _db;

        public IncidenciaDAL(IncidenciasCrecerDbContext db)
        {
            _db = db;
        }   

        public async Task<bool> RegistrarIncidencia(Incidencia incidencia)
        {
            try
            {
                await _db.Incidencia.AddAsync(incidencia);
                var registros = await _db.SaveChangesAsync();
                return registros > 0;
            }
            catch (Exception e)
            {

                throw;
            }
        }
    }
}
