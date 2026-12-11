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
    public string PhoneNumber { get; set; }

    [Required]
    public bool RegisteredOn { get; set; }

    public DateTime BirthDay { get; set; }
}