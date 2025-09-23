namespace EspacioCliente
{
    public class Cliente{
        public string Nombre{get;set;}
        public string Direccion{get;set;}
        public string Telefono{get;set;}
        public string DatosReferenciaDireccion{get;set;}

        public Cliente(string nom, string direc, string telf, string datosRef){
            this.Nombre = nom;
            this.Direccion = direc;
            this.Telefono = telf;
            this.DatosReferenciaDireccion = datosRef;
        } 

    }
}