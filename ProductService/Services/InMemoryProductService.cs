using System.Collections.Concurrent;
using ProductService.Models;

namespace ProductService.Services;

public sealed class InMemoryProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _products = new();
    private int _nextId = 2;

    public InMemoryProductService()
    {
        var product = new Product
        {
            Id = 1,
            Name = "Laptop",
            Description = "Development laptop",
            Price = 1200,
            StockQuantity = 10,
            CreatedAtUtc = DateTime.UtcNow
        };

        _products[product.Id] = product;
    }

    public Task<IReadOnlyCollection<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<ProductDto> products = _products.Values
            .OrderBy(product => product.Id)
            .Select(ToDto)
            .ToArray();

        return Task.FromResult(products);
    }

    public Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = _products.TryGetValue(id, out var existingProduct)
            ? ToDto(existingProduct)
            : null;

        return Task.FromResult(product);
    }

    public Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request.Name, request.Price, request.StockQuantity);

        var product = new Product
        {
            Id = Interlocked.Increment(ref _nextId),
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CreatedAtUtc = DateTime.UtcNow
        };

        _products[product.Id] = product;

        return Task.FromResult(ToDto(product));
    }

    public Task<ProductDto?> UpdateAsync(
        int id,
        UpdateProductRequest request,
        CancellationToken cancellationToken = default)
    {
        Validate(request.Name, request.Price, request.StockQuantity);

        if (!_products.TryGetValue(id, out var product))
        {
            return Task.FromResult<ProductDto?>(null);
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.UpdatedAtUtc = DateTime.UtcNow;

        _products[id] = product;

        return Task.FromResult<ProductDto?>(ToDto(product));
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_products.TryRemove(id, out _));
    }

    private static ProductDto ToDto(Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }

    private static void Validate(string name, decimal price, int stockQuantity)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new InvalidOperationException("Product name is required.");
        }

        if (price <= 0)
        {
            throw new InvalidOperationException("Product price must be greater than zero.");
        }

        if (stockQuantity < 0)
        {
            throw new InvalidOperationException("Stock quantity cannot be negative.");
        }
    }
}

