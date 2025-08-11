using WebApplication1.Application.Products;
using WebApplication1.Application.Common.Interfaces;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Infrastructure.Products;

public class ProductService(IRepository<Product> repo) : IProductService
{
    private readonly IRepository<Product> _repo = repo;

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        var entity = new Product { Name = request.Name, Price = request.Price };
        entity = await _repo.AddAsync(entity, ct);
        return new ProductDto(entity.Id, entity.Name, entity.Price);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity == null) return false;
        await _repo.DeleteAsync(entity, ct);
        return true;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct = default)
    {
        var list = await _repo.ListAsync(null, ct);
        return list.Select(p => new ProductDto(p.Id, p.Name, p.Price)).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity is null ? null : new ProductDto(entity.Id, entity.Name, entity.Price);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductRequest request, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        if (entity == null) return false;
        entity.Name = request.Name;
        entity.Price = request.Price;
        await _repo.UpdateAsync(entity, ct);
        return true;
    }
}
