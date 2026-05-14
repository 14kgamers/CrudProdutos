using CrudProdutos.Domain.Entities;

namespace CrudProdutos.Domain.Interfaces;

public interface IProdutoRepository
{
    Task<List<Produto>> ObterTodos();

    Task<Produto?> ObterPorId(int id);

    Task Adicionar(Produto produto);

    Task Atualizar(Produto produto);

    Task Remover(int id);
}