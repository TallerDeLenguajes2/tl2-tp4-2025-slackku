using EspacioCliente;
using EspacioCadete;
namespace EspacioPedido
{
    public class Pedido
    {
        private int nro;
        private string obs;
        private Cliente cliente;
        private EstadoPedido estado;
        private decimal montoAPagar;
        private Cadete cadeteEncargado;
        public int Nro { get => nro; set => nro = value; }
        public string Obs { get => obs; set => obs = value; }
        public Cliente Cliente { get => cliente; set => cliente = value; }
        public EstadoPedido Estado { get => estado; set => estado = value; }
        public decimal MontoAPagar { get => montoAPagar; set => montoAPagar = value; }
        public Cadete CadeteEncargado { get => cadeteEncargado; set => cadeteEncargado = value; }

        public Pedido(int nro, string obs, EstadoPedido estado, decimal montoAPagar, string nombre, string direc, string telef, string datosRef)
        {
            this.Nro = nro;
            this.Obs = obs;
            this.Cliente = new Cliente(nombre, direc, telef, datosRef);
            this.Estado = estado;
            this.MontoAPagar = montoAPagar;
        }

        public string VerDireccionCliente()
        {
            return this.Cliente.Direccion + " " + this.Cliente.DatosReferenciaDireccion;
        }

        public string VerDatosCliente()
        {
            return this.Cliente.Nombre;
        }

        // Aleatoriamente decidir si se entrego o no (mucho laburo estar poniendo SI/NO en cada entrega)
        public void GestionEntregas()
        {
            int rndEstado = new Random().Next(0, 1);
            this.Estado = (EstadoPedido)rndEstado + 2;
        }
    }

    public enum EstadoPedido
    {
        Pendiente,
        Activo,
        Entregado,
        Cancelado
    }
}