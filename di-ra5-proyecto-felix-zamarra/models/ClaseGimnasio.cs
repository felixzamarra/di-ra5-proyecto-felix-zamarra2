using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace di_ra5_proyecto_felix_zamarra.Modelo
{
    public class Socio
    {
        private int id;
        private string nombre;
        private string apellidos;
        private DateTime fechaInscripcion;
        private double cuota;
        private bool activo;

        public Socio() { }

        public Socio(int id, string nombre, string apellidos, DateTime fechaInscripcion, double cuota, bool activo)
        {
            this.id = id;
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.fechaInscripcion = fechaInscripcion;
            this.cuota = cuota;
            this.activo = activo;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellidos { get => apellidos; set => apellidos = value; }
        public DateTime FechaInscripcion { get => fechaInscripcion; set => fechaInscripcion = value; }
        public double Cuota { get => cuota; set => cuota = value; }
        public bool Activo { get => activo; set => activo = value; }
    }
}
