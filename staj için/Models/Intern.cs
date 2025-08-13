using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace staj_için.Models;

[Table("Intern")]
public partial class Intern
{
    [Key]
    public int ID { get; set; }

    [StringLength(50)]
    public string Name { get; set; } = null!;

    [StringLength(50)]
    public string Surname { get; set; } = null!;

    [StringLength(100)]
    public string School { get; set; } = null!;

    public DateOnly StartOfIntern { get; set; }

    public DateOnly EndOfIntern { get; set; }

    [StringLength(100)]
    public string Department { get; set; } = null!;

    public int? TotalDayOfIntern { get; set; }

    [InverseProperty("Intern")]
    public virtual Projeler? Projeler { get; set; }
}
