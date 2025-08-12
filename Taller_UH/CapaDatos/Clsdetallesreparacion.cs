using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

    namespace Taller_UH.CapaDatos
    {
        public class Clsdetallesreparacion
        {
            public int DetalleID { get; set; }
            public Clsreparaciones ReparacionID { get; set; }
            public int Descripcion { get; set; }
            public DateTime FechaInicio { get; set; }
            public DateTime FechaFin { get; set; }

        }
    }