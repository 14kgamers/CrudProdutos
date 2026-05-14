using CrudProdutos.Domain.Entities;
using CrudProdutos.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrudProdutos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoRepository _repository;

    public ProdutosController(IProdutoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> ObterTodos()
    {
        var produtos = await _repository.ObterTodos();

        return Ok(produtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var produto = await _repository.ObterPorId(id);

        if (produto == null)
            return NotFound();

        return Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(Produto produto)
    {
        await _repository.Adicionar(produto);

        return CreatedAtAction(nameof(ObterPorId),
            new { id = produto.Id }, produto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, Produto produto)
    {
        if (id != produto.Id)
            return BadRequest();

        await _repository.Atualizar(produto);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remover(int id)
    {
        await _repository.Remover(id);

        return NoContent();
    }
}