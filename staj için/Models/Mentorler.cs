using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace staj_için.Models;

[Table("Mentorler")]
public partial class Mentorler
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    public string Surname { get; set; } = null!;

    [StringLength(100)]
    public string Unit { get; set; } = null!;

    [StringLength(50)]
    public string WorkTime { get; set; } = null!;

    [StringLength(200)]
    public string JobDescription { get; set; } = null!;

    [InverseProperty("Mentor")]
    public virtual ICollection<Projeler> Projelers { get; set; } = new List<Projeler>();
}
