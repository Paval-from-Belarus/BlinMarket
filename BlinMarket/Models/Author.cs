using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlinMarket.Models;

[Table("authors")]
public class Author
{
    public required long Id { get; set; }

    [Required] public required string Name { get; set; }
    [Column] public string? Email { get; set; }
}