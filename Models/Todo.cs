
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Todo
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }
    public DateTime DeadLine { get; set; }

    [Required]
    [MaxLength(1000)]
    public required string Description { get; set; }
}