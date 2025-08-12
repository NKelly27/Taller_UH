using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Taller_UH.CapaDatos
{
    public class Clsreparaciones
    {
        public int ReparacionId { get; set; }
        public Clsequipos EquipoID { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public int Estado { get; set; }
    }
}