using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("incidentes")]
[Index("IdViaje", Name = "FK_Incidente_Viaje")]
public partial class Incidente
{
    [Key]
    public int IdIncidente { get; set; }

    public int IdViaje { get; set; }

    [Column(TypeName = "text")]
    public string Descripcion { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Fecha { get; set; }

    [Column(TypeName = "enum('Pendiente','Resuelto')")]
    public string? Estado { get; set; }

    [ForeignKey("IdViaje")]
    [InverseProperty("Incidentes")]
    public virtual Viaje IdViajeNavigation { get; set; } = null!;
}
