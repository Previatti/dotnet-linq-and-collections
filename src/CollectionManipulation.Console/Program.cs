using System;
using System.Collections.Generic;
using CollectionManipulation.Core.Models;
using CollectionManipulation.Core.Services;

var svc = new CollectionProcessorService();
var products = new List<Product>
{
	new Product(Guid.NewGuid(), "Apple", "Fruits", 1.5m, 100),
	new Product(Guid.NewGuid(), "Banana", "Fruits", 0.8m, 120),
	new Product(Guid.NewGuid(), "Desk", "Furniture", 150m, 5),
	new Product(Guid.NewGuid(), "Chair", "Furniture", 85m, 12),
	new Product(Guid.NewGuid(), "Lamp", "Electronics", 45.5m, 20),
};

Console.WriteLine("=== Filter (Price >= 10) ===");
foreach (var p in svc.FilterProductsLinq(products, 10m))
{
	Console.WriteLine($"{p.Name} - {p.Price}");
}

Console.WriteLine("\n=== Projection (Id, Name) ===");
foreach (var x in svc.ProjectProductsLinq(products))
{
	Console.WriteLine(x);
}

Console.WriteLine("\n=== Find 'Desk' ===");
var found = svc.FindProductLinq(products, "desk");
Console.WriteLine(found is null ? "Not found" : $"{found.Name} - {found.Price}");

Console.WriteLine("\n=== Sorted by Price ===");
foreach (var p in svc.SortProductsByPriceLinq(products))
{
	Console.WriteLine($"{p.Name} - {p.Price}");
}
