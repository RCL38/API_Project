using Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public record OrderDTOCreate(ICollection<OrderItemDto> OrderItems);
    public record OrderDTOGet(int Id ,DateOnly Date, decimal OrderSum, ICollection<OrderItemDto> OrderItems);
    public record OrderItemDto(string ProductName, int Quantity);

}
