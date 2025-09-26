using System.Text.Json;
using EspacioCadete;

namespace EspacioAccesoDatos
{

    public class AccesoADatosCadete
    {
        public List<Cadete> Obtener()
        {
            List<Cadete> listaCadete = new();
            string currentDirectory = Directory.GetCurrentDirectory();
            bool areWeDebugin = currentDirectory.Contains("bin");
            string fullPath = currentDirectory;
            if (areWeDebugin)
            {
                fullPath = currentDirectory.Split("bin")[0];
            }
            fullPath += "\\Cadetes.json";
            if (File.Exists(fullPath))
            {
                string contenidoLeido;
                using (StreamReader streamReader = new StreamReader(fullPath))
                {
                    contenidoLeido = streamReader.ReadToEnd();
                }
                listaCadete = JsonSerializer.Deserialize<List<Cadete>>(contenidoLeido);
            }
            return listaCadete;
        }
    }


}