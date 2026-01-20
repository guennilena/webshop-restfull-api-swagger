using System.ComponentModel.DataAnnotations;

namespace Webshop.EF.Models;

public class Cart
{
    public int Id { get; set; }

    [Required]
    public string Username { get; set; }

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}