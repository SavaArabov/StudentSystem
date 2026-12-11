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
    
    [Required]
    [Unicode(false)]
    public string Description { get; set; }
    
    [Required]
    public DateTime StartDate { get; set; }
    
    [Required]
    public DateTime EndDate { get; set; }
    
    [Required]
    public decimal Price { get; set; }

    
}