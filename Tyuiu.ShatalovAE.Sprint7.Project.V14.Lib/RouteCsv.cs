using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Tyuiu.ShatalovAE.Sprint7.Project.V14.Lib
{
    public static class RouteCsv
    {
        public static void Save(string path, List<Route> routes)
        {
            using var writer = new StreamWriter(path, false, Encoding.UTF8);
            foreach (Route route in routes)
            {
                writer.WriteLine($"{Quote(route.Number)},{Quote(route.TransportType)},{route.TravelMinutes}");
            }
        }
        public static List<Route> Load(string path)
        {
            var loaded = new List<Route>();
            using var reader = new Microsoft.VisualBasic.FileIO.TextFieldParser(path, Encoding.UTF8);
            reader.SetDelimiters(",");
            reader.HasFieldsEnclosedInQuotes = true;

            while (!reader.EndOfData)
            {
                string[] fields = reader.ReadFields()!;
                if (fields.Length != 3 || !int.TryParse(fields[2], out int minutes) || minutes <= 0)
                    throw new InvalidDataException("Ожидаются номер, вид транспорта и целое число минут больше нуля.");

                var route = new Route();
                route.Number = fields[0];
                route.TransportType = fields[1];
                route.TravelMinutes = minutes;
                loaded.Add(route);
            }
            return loaded;
        }
        private static string Quote(string value)
        {
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}