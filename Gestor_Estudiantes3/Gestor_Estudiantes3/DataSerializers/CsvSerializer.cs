using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

namespace DataSerializers
{
    public static class CsvSerializer
    {
        public static void Serialize(List<Estudiante> estudiantes, string path)
        {
            try
            {
                using (var writer = new StreamWriter(path))
                {
                    writer.WriteLine("Nombre,Edad,Nota1,Nota2,Nota3,Genero,Actividades");
                    foreach (var est in estudiantes)
                    {
                        string actividades = string.Join(";", est.Actividades);
                        writer.WriteLine(string.Format(CultureInfo.InvariantCulture,
                            "{0},{1},{2},{3},{4},{5},{6}",
                            est.Nombre, est.Edad, est.Nota1, est.Nota2, est.Nota3,
                            est.Genero, actividades));
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al guardar: {ex.Message}");
            }
        }

        public static List<Estudiante> Deserialize(string path)
        {
            var estudiantes = new List<Estudiante>();
            if (!File.Exists(path)) return estudiantes;

            try
            {
                using (var reader = new StreamReader(path))
                {
                    reader.ReadLine(); // Saltar encabezado
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var datos = line.Split(',');
                        if (datos.Length >= 7)
                        {
                            var est = new Estudiante
                            {
                                Nombre = datos[0],
                                Edad = int.Parse(datos[1]),
                                Nota1 = double.Parse(datos[2], CultureInfo.InvariantCulture),
                                Nota2 = double.Parse(datos[3], CultureInfo.InvariantCulture),
                                Nota3 = double.Parse(datos[4], CultureInfo.InvariantCulture),
                                Genero = datos[5]
                            };
                            var acts = datos[6].Split(';');
                            foreach (var a in acts)
                            {
                                if (!string.IsNullOrWhiteSpace(a))
                                    est.Actividades.Add(a);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al cargar: {ex.Message}");
            }
            return estudiantes;
        }
    }
}