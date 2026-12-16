using Microsoft.EntityFrameworkCore;
using StudentSystem;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class HomeWork
{
    [Key]
    public int Id { get; set; }

    [Required]
    [Unicode(false)]
    public string Content { get; set; }

    [Required]
    public ContentType Type { get; set; }

    [Required]
    public DateTime SubmissionTime { get; set; }

    [ForeignKey(nameof(Student))]
    public int StudentId { get; set; }

    public Student Student { get; set; }

    [ForeignKey(nameof(Course))]
    public int CourseId { get; set; }

    public Course Course { get; set; }

    public enum ContentType
    {
        Application = 1,
        Pdf = 2,
        Zip = 3
    }
}