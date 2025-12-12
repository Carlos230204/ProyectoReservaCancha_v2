using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.LogicaNegocio.DTOs
{
    public class TopAlumnoDTO
    {
        public int IdUsuario { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public int CantidadReservas { get; set; }
    }
}