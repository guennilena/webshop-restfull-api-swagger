using System.ComponentModel.DataAnnotations;

namespace Webshop.EF.Models;

public class Order
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; }

    public DateTime OrderDate { get; set; }

    /// <summary>
    /// Gesamtsumme
    /// </summary>
    public decimal TotalSum { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; }
}