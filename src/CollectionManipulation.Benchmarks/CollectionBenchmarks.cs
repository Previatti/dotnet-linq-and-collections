using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using CollectionManipulation.Core.Models;
using CollectionManipulation.Core.Services;

[MemoryDiagnoser]
public class CollectionBenchmarks
{
    private ICollectionProcessorService svc = null!;
    private List<Product> products = null!;

    [Params(1000, 10000)]
    public int N;

    [GlobalSetup]
    public void Setup()
    {
        svc = new CollectionProcessorService();
        products = new List<Product>(N);
        var rnd = new Random(42);
        for (int i = 0; i < N; i++)
        {
            products.Add(new Product(Guid.NewGuid(), $"Product{i}", i % 3 == 0 ? "A" : "B", (decimal)(rnd.NextDouble() * 100.0), rnd.Next(0, 1000)));
        }
    }

    // Filtering
    [Benchmark]
    public IReadOnlyList<Product> Filter_ForLoop() => svc.FilterProductsForLoop(products, 50m);

    [Benchmark]
    public IReadOnlyList<Product> Filter_Foreach() => svc.FilterProductsForeachLoop(products, 50m);

    [Benchmark]
    public IReadOnlyList<Product> Filter_Linq() => svc.FilterProductsLinq(products, 50m);

    // Projection
    [Benchmark]
    public IReadOnlyList<object> Project_ForLoop() => svc.ProjectProductsForLoop(products);

    [Benchmark]
    public IReadOnlyList<object> Project_Foreach() => svc.ProjectProductsForeachLoop(products);

    [Benchmark]
    public IReadOnlyList<object> Project_Linq() => svc.ProjectProductsLinq(products);

    // Find
    [Benchmark]
    public Product? Find_Foreach() => svc.FindProductForeachLoop(products, "Product999");

    [Benchmark]
    public Product? Find_Linq() => svc.FindProductLinq(products, "Product999");

    // Sort
    [Benchmark]
    public IReadOnlyList<Product> Sort_ForLoop() => svc.SortProductsByPriceForLoop(products);

    [Benchmark]
    public IReadOnlyList<Product> Sort_Linq() => svc.SortProductsByPriceLinq(products);
}
