using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace staj_için.Models;

[Table("Projeler")]
[Index("InternID", Name = "UQ__Projeler__6910ED834404CC1D", IsUnique = true)]
public partial class Projeler
{
    [Key]
    public int ID { get; set; }

    public int InternID { get; set; }

    public int MentorID { get; set; }

    [StringLength(100)]
    public string ProjectName { get; set; } = null!;

    [StringLength(300)]
    public string? ExplanationOfProject { get; set; }

    [StringLength(50)]
    public string? Platform { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly? AimOfFinishDate { get; set; }

    public DateOnly? RealFinishDate { get; set; }

    [StringLength(300)]
    public string? GoalOfProject { get; set; }

    [ForeignKey("InternID")]
    [InverseProperty("Projeler")]
    public virtual Intern Intern { get; set; } = null!;

    [ForeignKey("MentorID")]
    [InverseProperty("Projelers")]
    public virtual Mentorler Mentor { get; set; } = null!;
}
