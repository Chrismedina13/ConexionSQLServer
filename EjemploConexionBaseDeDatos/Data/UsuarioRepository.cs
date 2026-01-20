using System.Data.SqlClient;
using EjemploConexionBaseDeDatos.Models;

namespace EjemploConexionBaseDeDatos.Data
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [Obsolete]
        public IEnumerable<Usuarios> GetUsuarios()
        {
            var usuarios = new List<Usuarios>();
            using (var connection = new SqlConnection(_connectionString)) // Updated to use Microsoft.Data.SqlClient.SqlConnection
            {
                connection.Open();
                using (var command = new SqlCommand("SELECT * FROM Usuarios", connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(new Usuarios
                        {
                            Usuario = reader["Usuario"].ToString().Trim(),
                            Perfil = reader["Perfil"].ToString().Trim(),
                            Nombre = reader["Nombre"].ToString().Trim(),
                            FechaAlta = (DateTime)reader["FechaAlta"],
                            Password = reader["Password"].ToString().Trim(),
                            FechaBaja = reader["FechaBaja"] == DBNull.Value ? null : (DateTime?)reader["FechaBaja"],
                            HabilitadoAPIWhatsapp = (bool)reader["HabilitadoAPIWhatsapp"]
                        });
                    }
                }
            }
            return usuarios;
        }
    }
}