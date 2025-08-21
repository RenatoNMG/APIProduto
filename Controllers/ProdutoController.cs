using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinhaAPI.Data;
using MinhaAPI.Models;

namespace MinhaAPI.Controllers
{
    [Route("api/[controller]")] // define o nome da rota para acessar o controlador api/produto
    [ApiController]  // difine como como um controlador de API
    public class ProdutoController : ControllerBase
    {

        private readonly AppDbContext _contexDB;
        public ProdutoController(AppDbContext contexDB)
        {

            _contexDB = contexDB;

            // Construtor do controlador
            // Aqui você pode injetar serviços necessários, como o contexto do banco de dados
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var prosdutos = await _contexDB.Produtos.ToListAsync();
            return Ok(prosdutos);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Produto produto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);   // Retorna um erro 400 se o modelo for inválido
            }
            _contexDB.Produtos.Add(produto); // Adiciona o produto ao contexto do banco de dados
            await _contexDB.SaveChangesAsync();// Salva as alterações no banco de dados

            return Ok("Produto Criado");// Retorna o produto criado com um status 200 OK
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var produto = await _contexDB.Produtos.FindAsync(id); // Busca o produto pelo ID
            if (produto == null)
            {
                return NotFound($"Produto com ID {id} não encontrado"); // Retorna um erro 404 se o produto não for encontrado
            }
            _contexDB.Produtos.Remove(produto); // Remove o produto do contexto do banco de dados
            await _contexDB.SaveChangesAsync(); // Salva as alterações no banco de dados
            return Ok("Produto removido com sucesso"); // Retorna uma mensagem de sucesso
        }

        [HttpGet("{id}")]
        public async Task <IActionResult> GetById([FromRoute] int id)
        {
            var produto = await _contexDB.Produtos.FindAsync(id);
            if(produto == null)
            {
                return NotFound($"{nameof(Produto)}.");
            }
            return Ok(produto);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id ,[FromBody] Produto produto)
        {
            if(id != produto.Id)
            {
                BadRequest("id não corresponde");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            bool exists = await _contexDB.Produtos.AnyAsync(p => p.Id == id);
            if (!exists)
            {
                return NotFound(new {error = true, message = exists});
            }
            _contexDB.Entry(produto).State = EntityState.Modified; // Marca o produto como modificado
            await _contexDB.SaveChangesAsync();

            return Ok("Produto Atualizado");
        }

    }
}
