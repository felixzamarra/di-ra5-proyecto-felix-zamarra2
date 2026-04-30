using di_ra5_proyecto_felix_zamarra.Modelo;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace di_ra5_proyecto_felix_zamarra.Controlador
{
    public static class ControladorClaseGimnasio
    {
        public static List<ClaseGimnasio> listaClaseGimnasios = new List<ClaseGimnasio>();

        public static void guardarClasesXML()
        {
            try
            {
                using (var writer = new StreamWriter("clases.xml"))
                {
                    var namespaces = new XmlSerializerNamespaces();
                    namespaces.Add(string.Empty, string.Empty);
                    var serializer = new XmlSerializer(listaClaseGimnasios.GetType());
                    serializer.Serialize(writer, listaClaseGimnasios, namespaces);
                }
            }
            catch (Exception e) { }
        }

        public static void leerClasesXML()
        {
            try
            {
                string xml = File.ReadAllText("clases.xml");
                using (var reader = new StringReader(xml))
                {
                    XmlSerializer serializer = new XmlSerializer(listaClaseGimnasios.GetType());
                    listaClaseGimnasios = (List<ClaseGimnasio>)serializer.Deserialize(reader);
                }
            }
            catch (Exception e) { }
        }
    }
}