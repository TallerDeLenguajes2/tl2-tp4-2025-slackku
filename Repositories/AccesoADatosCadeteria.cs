using System.Text.Json;
using EspacioCadeteria;

namespace EspacioAccesoDatos
{

    public class AccesoADatosCadeteria
    {
        public Cadeteria Obtener()
        {
            Cadeteria cadeteria = new();
            string currentDirectory = Directory.GetCurrentDirectory();
            bool areWeDebugin = currentDirectory.Contains("bin");
            string fullPath = currentDirectory;
            if (areWeDebugin)
            {
                fullPath = currentDirectory.Split("bin")[0];
            }
            fullPath += "\\Cadeteria.json";
            if (File.Exists(fullPath))
            {
                string contenidoLeido;
                using (StreamReader streamReader = new StreamReader(fullPath))
                {
                    contenidoLeido = streamReader.ReadToEnd();
                }
                cadeteria = JsonSerializer.Deserialize<Cadeteria>(contenidoLeido);
            }
            return cadeteria;
        }
    }


}