using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Taller_UH.CapaDatos
{
    public class Clsasignaciones
    {
        public int AsignacionID { get; set; }
        public Clsreparaciones ReparacionID { get; set; }
        public Clstecnicos TecnicoID { get; set; }
        public DateTime FechaAsignacion { get; set; }
    }
}