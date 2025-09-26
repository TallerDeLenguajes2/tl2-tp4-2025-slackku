using System.Text.Json;
using EspacioCadete;
using EspacioCadeteria;
using EspacioPedido;

public class DataBreeder
{
    List<string> nombresPersonas = new List<string> { "Jorge", "Carlos", "Pepe", "Alberto", "Yamal", "Jose", "Sebastian" };
    List<string> nombresCalle = new List<string> { "La Esquina", "La no Esquina", "Calle Plaza" };
    List<string> nombresCadeteria = new List<string> { "La mejor Cadeteria", "La peor Cadeteria", "Gran Cadeteria" };

    public Pedido generarPedido(int nroPed)
    {
        Random rnd = new Random();
        string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
        string direccion = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
        string telefono = $"3693654{rnd.Next(100, 999)}";
        string pp = $"{rnd.Next(400, 9000)}.{rnd.Next(10, 99)}";
        decimal precio = decimal.Parse(pp);
        Pedido ped = new Pedido(nroPed, "Ninguna", EstadoPedido.Pendiente, precio, nombre, direccion, telefono, "");
        return ped;
    }

    public Cadeteria generarCadeteria()
    {
        Random rnd = new();
        string nombre = nombresCadeteria[rnd.Next(0, nombresCadeteria.Count)];
        string telefonoCadeteria = $"3693654{rnd.Next(100, 999)}";
        return new Cadeteria(nombre, telefonoCadeteria);
    }

    public Cadete generarCadete(int idCad)
    {
        Random rnd = new();
        string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
        string direccionCad = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
        string telefonoCad = $"3693654{rnd.Next(100, 999)}";
        return new Cadete(idCad, nombre, direccionCad, telefonoCad);
    }

    public void crearJsonCadetes(string path)
    {
        Random rnd = new();
        List<Cadete> listaCadetes = new();
        string jsonString;
        for (int i = 0; i < rnd.Next(1, 40); i++)
        {
            Cadete cadete = generarCadete(i);
            listaCadetes.Add(cadete);
        }
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(listaCadetes, options);
        }
        catch (Exception) { throw; }

        try
        {
            File.WriteAllText(path, jsonString);
        }
        catch (Exception) { throw; }

    }

    public void crearJsonPedidos(string path, List<Cadete> listaCadetes)
    {
        Random rnd = new();
        List<Pedido> listaPedidos = new();
        string jsonString;
        for (int i = 0; i < rnd.Next(5, 15); i++)
        {
            Pedido pedido = generarPedido(i);
            pedido.IdCadeteEncargado = rnd.Next(0, listaCadetes.Count() - 1);
            listaPedidos.Add(pedido);
        }
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(listaPedidos, options);
        }
        catch (Exception) { throw; }
        try
        {
            File.WriteAllText(path, jsonString);
        }
        catch (Exception) { throw; }
    }

    public void crearJsonCadeteria(string path)
    {
        Random rnd = new();
        string jsonString;
        Cadeteria cadeteria = generarCadeteria();
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(cadeteria, options);
        }
        catch (Exception) { throw; }
        try
        {
            File.WriteAllText(path, jsonString);
        }
        catch (Exception) { throw; }
    }


}