using Microsoft.AspNetCore.Mvc;
using MinhaAPI.Data;

namespace MinhaAPI.Controllers

{
    [Route("API/[cotroller]")]
    [ApiController] //Define o controlador como um controlador de API
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        private readonly AppDbContext _contexDB;
        public UsuarioController(AppDbContext contexDB)
        {

            _contexDB = contexDB;

        }

        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _contexDB.Usuarios.ToListAsync();
            return Ok(usuarios);

        }

    }
}
