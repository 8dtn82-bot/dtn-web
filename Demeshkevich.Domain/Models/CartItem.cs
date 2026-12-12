using Demeshkevich.Domain.Entities;

namespace Demeshkevich.Domain.Models;

public class CartItem
{
    public Dish Item { get; set; }
    public int Qty { get; set; }
}
