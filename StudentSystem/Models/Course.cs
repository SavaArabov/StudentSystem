using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace StudentSystem;

public class Course
{
    [Key] 
    public int ID { get; set; }
    
    [Required]
    [MaxLength(80)]
    public string Name { get; set; }
    
    public string? Description { get; set; }
    
    [Required]
    public DateTime StartDate { get; set; }
    
    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public decimal Price { get; set; }

    public ICollection<Student> Students { get; set; } = new List<Student>();

    public ICollection<Resource> Resources { get; set; } = new List<Resource>();

    public ICollection<HomeWork> Homeworks { get; set; } = new List<HomeWork>();


}