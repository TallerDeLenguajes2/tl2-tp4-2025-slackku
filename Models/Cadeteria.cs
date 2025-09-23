using System.Collections.ObjectModel;
using System.Globalization;
using EspacioCadete;
using EspacioPedido;
namespace EspacioCadeteria
{
    public class Cadeteria
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public List<Cadete> ListadoCadetes { get; set; }
        public List<Pedido> ListadoPedidos { get; set; }

        public Cadeteria()
        {
            this.ListadoCadetes = new();
            this.ListadoPedidos = new();
        }
        public Cadeteria(string nombre, string telefono)
        {
            this.Nombre = nombre;
            this.Telefono = telefono;
            this.ListadoCadetes = new();
            this.ListadoPedidos = new();
            int numCadetes = new Random().Next(8, 20);
            DataBreeder dbr = new DataBreeder();
            for (int i = 0; i < numCadetes; i++)
            {
                Cadete cadete = dbr.generarCadete();
                cadete.Id = i;
                ListadoCadetes.Add(cadete);
            }
        }

        public decimal JornalACobrar(int idCadete)
        {
            int pedidosEntregados = this.ListadoPedidos.FindAll(p => p.CadeteEncargado.Id.Equals(idCadete) && p.Estado.Equals(EstadoPedido.Entregado)).Count;
            return 500 * pedidosEntregados;
        }

        public void AgregarCadete(int id, string nombre, string direccion, string telefono)
        {
            Cadete cadete = new Cadete(id, nombre, direccion, telefono);
            this.ListadoCadetes.Add(cadete);
        }

        public Informe Informe()
        {
            IEnumerable<Pedido> pedidosEntregados =
                from pedido in this.ListadoPedidos
                where pedido.Estado == EstadoPedido.Entregado
                select pedido;
            int totalRealizados = pedidosEntregados.Count();
            decimal pagaACadetes = 0;
            ListadoCadetes.ForEach(c => pagaACadetes += JornalACobrar(c.Id));
            decimal gananciaBruta = pedidosEntregados
                                    .Sum(p => p.MontoAPagar);
            Informe informeCadeteria = new();
            List<ResumenCadete> resumenesCadetes = new();
            this.ListadoCadetes.ForEach(c =>
            {
                var pedidosEntregadosCadete = pedidosEntregados.Where(p => p.CadeteEncargado.Id == c.Id);

                ResumenCadete resumenCadete = new();
                resumenCadete.PedidosEntregados = (from pedido in pedidosEntregados where pedido.CadeteEncargado.Id == c.Id select pedido.Nro).ToList();
                int cantidadEntregada = pedidosEntregadosCadete.Count();
                resumenCadete.CantidadPedidosRealizados = cantidadEntregada;
                resumenCadete.CadeteId = c.Id;
                resumenCadete.ProporcionEntragada = cantidadEntregada / totalRealizados;
                resumenesCadetes.Add(resumenCadete);
                pagaACadetes += JornalACobrar(c.Id);
            });
            informeCadeteria.CantidadPedidosRealizados = totalRealizados;
            informeCadeteria.GananciaBruta = gananciaBruta;
            informeCadeteria.PagaACadetes = pagaACadetes;
            informeCadeteria.ResumenActividadCadetes = resumenesCadetes;
            return informeCadeteria;
        }

        public List<Tuple<int, int>> MostrarAsignacionPedidos()
        {
            List<Tuple<int, int>> listaAsignaciones = new();
            this.ListadoPedidos.ForEach(p => listaAsignaciones.Add(new Tuple<int, int>(p.Nro, p.CadeteEncargado.Id)));
            return listaAsignaciones;
        }

        public void AsignarCadeteAPedidos(int idPed, int idCad)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(idPed));
            CambiarEstadoPedido(idPed, (int)EstadoPedido.Activo);
            Cadete cad = this.ListadoCadetes.Find(c => c.Id.Equals(idCad));
            ped.CadeteEncargado = cad;
        }

        public void EntregarPedido(int nroPedido)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(nroPedido));
            if (!ped.Equals(null))
            {
                ped.GestionEntregas();
            }
        }

        public void ReasignarPedido(int nroPed, int idDestino)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(nroPed));
            Cadete cad = this.ListadoCadetes.Find(c => c.Id.Equals(idDestino));
            if (!ped.Equals(null) && !cad.Equals(null))
            {
                ped.CadeteEncargado = cad;
            }
        }

        // Alta de pedido aleatoria
        public void AltaPedidos(Pedido pedido)
        {
            this.ListadoPedidos.Add(pedido);
        }

        public void CambiarEstadoPedido(int nroPedido, int estadoPedido)
        {
            Pedido pedido = ListadoPedidos.Find(p => p.Nro == nroPedido);
            pedido.Estado = (EstadoPedido)estadoPedido;
        }

        public void CargarPedidoAuto()
        {
            DataBreeder dbr = new DataBreeder();
            Pedido pedido = dbr.generarPedido(this.ListadoPedidos.Count());
            this.ListadoPedidos.Add(pedido);
        }

    }
}