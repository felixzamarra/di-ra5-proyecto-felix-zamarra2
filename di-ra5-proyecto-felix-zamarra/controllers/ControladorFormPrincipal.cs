using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di_ra5_proyecto_felix_zamarra.Controlador
{
    public class ControladorFormPrincipal
    {
        public static int indiceModificar = -1;
        public static int indiceBuscar = -1;

        public static int IndiceModificar { get => indiceModificar; set => indiceModificar = value; }
        public static int IndiceBuscar { get =>  indiceBuscar; set => indiceBuscar = value; }
    }
}
