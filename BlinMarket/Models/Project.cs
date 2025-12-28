using System.ComponentModel.DataAnnotations.Schema;

namespace BlinMarket.Models;

[Table("projects")]
public class Project
{
    public long Id { get; set; }
    public string Name { get; set; }
}