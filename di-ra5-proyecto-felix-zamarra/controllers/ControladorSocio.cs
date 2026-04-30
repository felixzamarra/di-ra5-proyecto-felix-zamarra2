using di_ra5_proyecto_felix_zamarra.Modelo;
using di_ra5_proyecto_felix_zamarra.Vista;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace di_ra5_proyecto_felix_zamarra.Controlador
{
    public static class ControladorSocio
    {
        public static List<Socio> listaSocios = new List<Socio>();

        public static void cargarValoresPrueba()
        {
            string[] nombres = { "José", "María", "Juan", "Joaquín", "Santiago", "Sergio", "Hugo", "Daniel", "Javier", "Antonio", "Diego", "Eduardo", "Jaime", "Salvador", "Marcos", "Jesús", "Rubén", "Jorge", "Ramón", "Antonio", "Jaime", "Antonio", "Rafael", "Gabriel", "Mario", "Adrián", "Rafael", "Jaime", "Vicente", "Adrián", "Manuel", "Antonio", "Julio", "Gabriel", "Diego", "Manuel", "Francisco", "Fernando", "Eduardo", "Marcos", "Alejandro", "Ricardo", "Javier", "Mario", "David", "Víctor", "Gabriel", "Gabriel", "Daniel", "Javier" };
            string[] apellidos = { "Ortega Suárez", "Fernández Ortíz", "Garrido Castillo", "González Martín", "Gil Castillo", "Martín Gutiérrez", "Lozano Díaz", "Núñez Ramos", "Domínguez García", "Gil Gil", "Muñoz Marín", "Cruz Suárez", "Domínguez Guerrero", "Núñez Álvarez", "López Ortega", "Jiménez Morales", "Martín Gutiérrez", "Ramos Castillo", "Morales Rodríguez", "Cortés Alonso", "Gutiérrez Castillo", "Gutiérrez Iglesias", "Caño Blanco", "Iglesias Marín", "Suárez Santos", "Domínguez Ruiz", "Moreno López", "Moreno Morales", "Álvarez Muñoz", "Guerrero Castro", "Moreno Díaz", "Medina Domínguez", "Iglesias Morales", "Blanco Sanz", "Marín Martínez", "Castro Lozano", "Iglesias Ortíz", "Rodríguez Navarro", "Santos Caño", "Moreno Medina", "Hernández Blanco", "Martín González", "Cortés Santos", "Molina Díaz", "Santos Jiménez", "Gutiérrez Gil", "Iglesias Blanco", "Romero Ramos", "Sanz Sánchez", "González Marín" };

            Random random = new Random();
            for (int i = 1; i <= 50; i++)
            {
                string fecha = $"{random.Next(1, 31)}/{random.Next(1, 12)}/2024";
                listaSocios.Add(new Socio(i, nombres[i-1], apellidos[i-1], DateTime.Parse(fecha), Math.Round(random.NextDouble() * (3000 - 1200) + 1200, 2), random.NextDouble() >= 0.5));
            }
        }

        public static void guardarSociosXML()
        {
            try
            {
                using (var writer = new StreamWriter("socios.xml"))
                {
                    var namespaces = new XmlSerializerNamespaces();
                    namespaces.Add(string.Empty, string.Empty);
                    var serializer = new XmlSerializer(listaSocios.GetType());
                    serializer.Serialize(writer, listaSocios, namespaces);
                }
            }
            catch (Exception e) { }
        }

        public static void leerSociosXML()
        {
            try
            {
                string xml = File.ReadAllText("socios.xml");
                using (var reader = new StringReader(xml))
                {
                    XmlSerializer serializer = new
                    XmlSerializer(listaSocios.GetType());
                    listaSocios = (List<Socio>)serializer.Deserialize(reader);
                }
            }
            catch (Exception e) { }
        }
    }
}
