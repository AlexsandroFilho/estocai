using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using estocai.Models;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace estocai.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AdicionaProduto(Produto produto)
        {

            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors);
                foreach (var error in errors)
                {
                    Console.WriteLine($"Erro: {error.ErrorMessage}");
                }
                return BadRequest(ModelState);
            }

            _context.Add(produto);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ObterProdutoPorId), new { id = produto.Id }, produto);
        }

        [HttpGet("{id}")]
        public IActionResult ObterProdutoPorId(int id)
        {
            var produtoNoBanco = _context.Produtos.Find(id);
            if (produtoNoBanco == null)
                return NotFound();

            return Ok(produtoNoBanco);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarDadosProduto(int id, Produto produto)
        {
            var produtoNoBanco = _context.Produtos.Find(id);
            if (produtoNoBanco == null)
                return NotFound();

            produtoNoBanco.Nome = produto.Nome;
            produtoNoBanco.Descricao = produto.Descricao;
            produtoNoBanco.QuantidadeEmEstoque = produto.QuantidadeEmEstoque;

            _context.Produtos.Update(produtoNoBanco);
            await _context.SaveChangesAsync();

            return Ok(produtoNoBanco);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarProduto(int id)
        {
            var produtoNoBanco = _context.Produtos.Find(id);
            if (produtoNoBanco == null)
                return NotFound();

            _context.Produtos.Remove(produtoNoBanco);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}