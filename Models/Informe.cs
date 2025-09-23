using EspacioPedido;

namespace EspacioCadeteria
{
    public class Informe
    {
        public int CantidadPedidosRealizados { get; set; }
        public decimal PagaACadetes { get; set; }
        public decimal GananciaBruta { get; set; }
        public List<ResumenCadete> ResumenActividadCadetes { get; set; }

    }

    public class ResumenCadete
    {
        public int CadeteId { get; set; }
        public int CantidadPedidosRealizados { get; set; }
        public List<int> PedidosEntregados { get; set; }

        public decimal ProporcionEntragada { get; set; }
        public ResumenCadete()
        {
            this.PedidosEntregados = new();
            this.CantidadPedidosRealizados = 0;
        }

    }


}