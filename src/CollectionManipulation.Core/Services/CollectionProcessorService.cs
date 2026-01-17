using System;
using System.Collections.Generic;
using System.Linq;
using CollectionManipulation.Core.Models;

namespace CollectionManipulation.Core.Services;

public class CollectionProcessorService : ICollectionProcessorService
{
    // Filtering Examples
    public IReadOnlyList<Product> FilterProductsForLoop(IReadOnlyList<Product> products, decimal minPrice)
    {
        var filteredProducts = new List<Product>();
        for (int i = 0; i < products.Count; i++)
        {
            if (products[i].Price >= minPrice)
            {
                filteredProducts.Add(products[i]);
            }
        }
        return filteredProducts.AsReadOnly();
    }

    public IReadOnlyList<Product> FilterProductsForeachLoop(IReadOnlyList<Product> products, decimal minPrice)
    {
        var filteredProducts = new List<Product>();
        foreach (var product in products)
        {
            if (product.Price >= minPrice)
            {
                filteredProducts.Add(product);
            }
        }
        return filteredProducts.AsReadOnly();
    }

    public IReadOnlyList<Product> FilterProductsLinq(IReadOnlyList<Product> products, decimal minPrice)
    {
        return products.Where(p => p.Price >= minPrice).ToList().AsReadOnly();
    }

    // Projection Examples
    public IReadOnlyList<object> ProjectProductsForLoop(IReadOnlyList<Product> products)
    {
        var projectedProducts = new List<object>();
        for (int i = 0; i < products.Count; i++)
        {
            projectedProducts.Add(new { products[i].Id, products[i].Name });
        }
        return projectedProducts.AsReadOnly();
    }

    public IReadOnlyList<object> ProjectProductsForeachLoop(IReadOnlyList<Product> products)
    {
        var projectedProducts = new List<object>();
        foreach (var product in products)
        {
            projectedProducts.Add(new { product.Id, product.Name });
        }
        return projectedProducts.AsReadOnly();
    }

    public IReadOnlyList<object> ProjectProductsLinq(IReadOnlyList<Product> products)
    {
        return products.Select(p => new { p.Id, p.Name }).ToList().AsReadOnly();
    }

    // Find Examples
    public Product? FindProductForeachLoop(IReadOnlyList<Product> products, string productName)
    {
        foreach (var product in products)
        {
            if (string.Equals(product.Name, productName, StringComparison.OrdinalIgnoreCase))
                return product;
        }
        return null;
    }

    public Product? FindProductLinq(IReadOnlyList<Product> products, string productName)
    {
        return products.FirstOrDefault(p => string.Equals(p.Name, productName, StringComparison.OrdinalIgnoreCase));
    }

    // Sorting Examples
    public IReadOnlyList<Product> SortProductsByPriceForLoop(IReadOnlyList<Product> products)
    {
        var copy = products.ToList();
        copy.Sort((a, b) => a.Price.CompareTo(b.Price));
        return copy.AsReadOnly();
    }

    public IReadOnlyList<Product> SortProductsByPriceLinq(IReadOnlyList<Product> products)
    {
        return products.OrderBy(p => p.Price).ToList().AsReadOnly();
    }
}
