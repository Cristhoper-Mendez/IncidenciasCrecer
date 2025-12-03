using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IncidenciasCrecer.Entidades.DTOs
{
    public class ActualizacionIncidenciaDTO
    {
        public int NuevoEstado { get; set; }
        public string Comentario { get; set; }
        public int Usuario { get; set; }
    }
}
