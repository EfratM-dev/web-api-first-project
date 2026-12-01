using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record ToOrderItemDTO(string ProductName ,int Quantity, decimal Price);
    public record FromOrderItemDTO(int ProductId ,int Quantity);
}
