using System;

namespace CollectionManipulation.Core.Models;

public record Product(
    Guid Id,
    string Name,
    string Category,
    decimal Price,
    int StockQuantity
);
