using System.Text.Json;
using EspacioPedido;

namespace EspacioAccesoDatos
{
    public class AccesoADatosPedido
    {
        public List<Pedido> Obtener()
        {
            List<Pedido> listaPedido = new();
            string currentDirectory = Directory.GetCurrentDirectory();
            bool areWeDebugin = currentDirectory.Contains("bin");
            string fullPath = currentDirectory;
            if (areWeDebugin)
            {
                fullPath = currentDirectory.Split("bin")[0];
            }
            fullPath += "\\Pedidos.json";
            if (File.Exists(fullPath))
            {
                string contenidoLeido;
                using (StreamReader streamReader = new StreamReader(fullPath))
                {
                    contenidoLeido = streamReader.ReadToEnd();
                }
                listaPedido = JsonSerializer.Deserialize<List<Pedido>>(contenidoLeido);
            }
            return listaPedido;
        }

    }
}