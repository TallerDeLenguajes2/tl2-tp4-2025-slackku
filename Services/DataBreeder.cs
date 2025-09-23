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
        // Hacer metodos que retornen direccion y telefono random para no repetir en cada BreedData lo mismo (NO HACER)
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

    public Cadete generarCadete()
    {
        Random rnd = new();
        string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
        string direccionCad = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
        string telefonoCad = $"3693654{rnd.Next(100, 999)}";
        return new Cadete(0, nombre, direccionCad, telefonoCad);
    }

}