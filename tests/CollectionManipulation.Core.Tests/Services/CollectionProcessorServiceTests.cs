using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using CollectionManipulation.Core.Models;
using CollectionManipulation.Core.Services;

namespace CollectionManipulation.Core.Tests.Services;

public class CollectionProcessorServiceTests
{
    private static IReadOnlyList<Product> SampleProducts()
    {
        return new List<Product>
        {
            new Product(Guid.NewGuid(), "Apple", "Fruits", 1.5m, 100),
            new Product(Guid.NewGuid(), "Banana", "Fruits", 0.8m, 120),
            new Product(Guid.NewGuid(), "Desk", "Furniture", 150m, 5),
            new Product(Guid.NewGuid(), "Chair", "Furniture", 85m, 12),
            new Product(Guid.NewGuid(), "Lamp", "Electronics", 45.5m, 20),
        };
    }

    [Fact]
    public void FilterProducts_ForLoop_Equals_Linq()
    {
        var svc = new CollectionProcessorService();
        var products = SampleProducts();
        var minPrice = 10m;

        var forLoop = svc.FilterProductsForLoop(products, minPrice).Select(p => p.Name);
        var linq = svc.FilterProductsLinq(products, minPrice).Select(p => p.Name);

        Assert.Equal(linq.OrderBy(x => x), forLoop.OrderBy(x => x));
    }

    [Fact]
    public void ProjectProducts_ForLoop_Equals_Linq()
    {
        var svc = new CollectionProcessorService();
        var products = SampleProducts();

        var forLoop = svc.ProjectProductsForLoop(products).Select(x => x.ToString());
        var linq = svc.ProjectProductsLinq(products).Select(x => x.ToString());

        Assert.Equal(linq.OrderBy(x => x), forLoop.OrderBy(x => x));
    }

    [Fact]
    public void FindProduct_ForLoop_Equals_Linq()
    {
        var svc = new CollectionProcessorService();
        var products = SampleProducts();
        var name = "desk"; // case-insensitive

        var f = svc.FindProductForeachLoop(products, name);
        var l = svc.FindProductLinq(products, name);

        Assert.NotNull(f);
        Assert.NotNull(l);
        Assert.Equal(f?.Name, l?.Name);
    }

    [Fact]
    public void SortProductsByPrice_ForLoop_Equals_Linq()
    {
        var svc = new CollectionProcessorService();
        var products = SampleProducts();

        var f = svc.SortProductsByPriceForLoop(products).Select(p => p.Price);
        var l = svc.SortProductsByPriceLinq(products).Select(p => p.Price);

        Assert.Equal(l, f);
    }
}
