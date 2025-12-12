using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class Facultad
    {
        public int IdFacultad { get; set; }
        public string Nombre { get; set; } = null!;

        public ICollection<AlumnosDb> Alumnos { get; set; } = new List<AlumnosDb>();
    }
}
