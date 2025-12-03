using IncidenciasCrecer.Datos;
using IncidenciasCrecer.Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidenciasCrecer.Negocio
{
    public class IncidenciaBLL
    {
        private readonly IncidenciaDAL _dal;
        private readonly SeveridadesDAL _severidadesDAL;

        public IncidenciaBLL(IncidenciaDAL dal, SeveridadesDAL severidadesDAL)
        {
            _dal = dal;
            _severidadesDAL = severidadesDAL;
        }

        public async Task<bool> CrearIncidencia(Incidencia incidencia, int usuario)
        {
            if (string.IsNullOrWhiteSpace(incidencia.Titulo))
                throw new ArgumentException("El título no puede estar vacío.");

            if (incidencia.Descripcion.Length < 10)
                throw new ArgumentException("La descripción debe tener mínimo 10 caracteres.");

            var severidadesValidas = await _severidadesDAL.ObtenerSeveridades();


            if (!severidadesValidas.Any(x => x.Id == incidencia.Severidad))
                throw new ArgumentException("Severidad no válida.");

            incidencia.Estado = 1;
            incidencia.FechaRegistro = DateTime.Now;

            var resultado = await _dal.RegistrarIncidencia(incidencia);

            if (!resultado)
            {
                throw new ArgumentException("Error al registrar la incidencia.");
            }
            return resultado;
        }
    }
}
