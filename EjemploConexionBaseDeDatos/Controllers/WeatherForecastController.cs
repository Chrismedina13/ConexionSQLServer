using Microsoft.AspNetCore.Mvc;
using EjemploConexionBaseDeDatos.Data;
using EjemploConexionBaseDeDatos.Models;

namespace EjemploConexionBaseDeDatos.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly UsuarioRepository _usuarioRepository;

        public WeatherForecastController(IConfiguration configuration)
        {
            _usuarioRepository = new UsuarioRepository(configuration);
        }

        [HttpGet(Name = "GetUsuarios")]
        public IEnumerable<Usuarios> Get()
        {
            return _usuarioRepository.GetUsuarios();
        }
    }
}
