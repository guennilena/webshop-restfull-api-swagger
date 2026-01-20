using System.ComponentModel.DataAnnotations;

namespace Webshop.EF.Models;

public class OrderItem
{
    public int Id { get; set; }

    [Required]
    public string ProductName { get; set; }

    public int Amount { get; set; }

    public decimal PriceAtOrderDate { get; set; }
}