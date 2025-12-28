using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlinMarket.Models;

[Table("years")]
public class Event
{
    public long Id { get; set; }
    [Required] public string Title { get; set; }
    [Required] public DateTime Date { get; set; }
    [Required] public string Description { get; set; }

    public ICollection<Project> Projects { get; set; }
}