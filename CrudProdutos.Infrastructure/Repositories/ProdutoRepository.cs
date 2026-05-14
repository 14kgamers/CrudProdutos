using CrudProdutos.Domain.Entities;
using CrudProdutos.Domain.Interfaces;
using CrudProdutos.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CrudProdutos.Infrastructure.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> ObterTodos()
    {
        return await _context.Produtos.ToListAsync();
    }

    public async Task<Produto?> ObterPorId(int id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task Adicionar(Produto produto)
    {
        await _context.Produtos.AddAsync(produto);
        await _context.SaveChangesAsync();
    }

    public async Task Atualizar(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
    }

    public async Task Remover(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);

        if (produto != null)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }
    }
}