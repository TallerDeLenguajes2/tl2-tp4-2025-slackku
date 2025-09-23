using EspacioPedido;
namespace EspacioCadete
{
    public class Cadete
    {
        private int id;
        private string nombre;
        private string direccion;
        private string telefono;
        public int Id { get { return this.id; } set => this.id = value; }
        public string Nombre { get { return this.nombre; } set => this.nombre = value; }
        public string Direccion { get { return this.direccion; } set => this.direccion = value; }
        public string Telefono { get { return this.telefono; } set => this.telefono = value; }

        public Cadete(int id, string nombre, string direccion, string telefono)
        {
            this.Id = id;
            this.Nombre = nombre;
            this.Direccion = direccion;
            this.Telefono = telefono;
        }

    }


}