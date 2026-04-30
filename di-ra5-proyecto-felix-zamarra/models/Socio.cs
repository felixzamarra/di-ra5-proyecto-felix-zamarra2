using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di_ra5_proyecto_felix_zamarra.Modelo
{
    public class ClaseGimnasio
    {
        private int idSocio;
        private int idClase;
        private string nombre;
        private string tipo;
        private DateTime fecha;

        public ClaseGimnasio() { }

        public ClaseGimnasio(int idSocio, int idClase, string nombre, string tipo, DateTime fecha)
        {
            this.idSocio = idSocio;
            this.idClase = idClase;
            this.nombre = nombre;
            this.tipo = tipo;
            this.fecha = fecha;
        }

        public int IdSocio { get =>  idSocio; set => idSocio = value;}
        public int IdClase {  get => idClase;  set => idClase = value;}
        public string Nombre { get => nombre;  set => nombre = value;}
        public string Tipo { get => tipo; set => tipo = value; }
        public DateTime Fecha { get => fecha;  set => fecha = value;}
    }
}
