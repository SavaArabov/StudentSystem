using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace StudentSystem;

public class Student
{
    [Key] 
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(10)]
    [Unicode(false)]
    public string? PhoneNumber { get; set; }

    [Required]
    public DateTime RegisteredOn { get; set; }

    public DateTime? BirthDay { get; set; }

    public ICollection<Course> Courses { get; set; }

    public ICollection<HomeWork> Homeworks { get; set; }
}