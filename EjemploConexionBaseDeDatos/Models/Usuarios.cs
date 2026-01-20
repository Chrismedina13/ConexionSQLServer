namespace EjemploConexionBaseDeDatos.Models
{
    public class Usuarios
    {
        public string Usuario { get; set; }
        public string Perfil { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaAlta { get; set; }
        public string Password { get; set; }
        public DateTime? FechaBaja { get; set; }
        public bool HabilitadoAPIWhatsapp { get; set; }
    }
}