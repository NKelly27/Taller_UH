using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

    namespace Taller_UH.CapaDatos
    {
        public class Clsequipos
        {
            public int EquipoID { get; set; }
            public int TipoEquipo { get; set; }
            public int Modelo { get; set; }
            public Clsusuarios UsuarioID { get; set; }
        }
    }