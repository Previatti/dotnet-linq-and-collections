using CollectionManipulation.Core.Models;
using System.Collections.Generic;

namespace CollectionManipulation.Core.Services;

public interface ICollectionProcessorService
{
    IReadOnlyList<Product> FilterProductsForLoop(IReadOnlyList<Product> products, decimal minPrice);
    IReadOnlyList<Product> FilterProductsForeachLoop(IReadOnlyList<Product> products, decimal minPrice);
    IReadOnlyList<Product> FilterProductsLinq(IReadOnlyList<Product> products, decimal minPrice);

    IReadOnlyList<object> ProjectProductsForLoop(IReadOnlyList<Product> products);
    IReadOnlyList<object> ProjectProductsForeachLoop(IReadOnlyList<Product> products);
    IReadOnlyList<object> ProjectProductsLinq(IReadOnlyList<Product> products);

    Product? FindProductForeachLoop(IReadOnlyList<Product> products, string productName);
    Product? FindProductLinq(IReadOnlyList<Product> products, string productName);

    IReadOnlyList<Product> SortProductsByPriceForLoop(IReadOnlyList<Product> products);
    IReadOnlyList<Product> SortProductsByPriceLinq(IReadOnlyList<Product> products);
}
