using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlinMarket.Models;

[Table("years")]
public class Year
{
    public long Id { get; set; }
    [Required] public string Name { get; set; }

    public ICollection<Project> Projects { get; set; }
}