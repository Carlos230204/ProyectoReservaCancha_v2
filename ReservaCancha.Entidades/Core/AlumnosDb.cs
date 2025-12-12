using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ReservaCancha.Entidades.Core
{
    public class AlumnosDb
    {
        public int IdAlumno { get; set; }
        public int IdFacultad { get; set; }
        public string NombreCompleto { get; set; } = null!;
        public string CorreoInstitucional { get; set; } = null!;
        public string CodigoAlumno { get; set; } = null!;
        public string? TipoDocumento { get; set; }
        public string? NumeroDocumento { get; set; }

        public Facultad Facultad { get; set; } = null!;
    }
}