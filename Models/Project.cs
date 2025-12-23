using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models;

public class Project
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}