using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("mantenimientos")]
[Index("IdVehiculo", Name = "FK_Mantenimiento_Vehiculo")]
public partial class Mantenimiento
{
    [Key]
    public int IdMantenimiento { get; set; }

    public int IdVehiculo { get; set; }

    public DateOnly Fecha { get; set; }

    [Column(TypeName = "text")]
    public string? Descripcion { get; set; }

    [Precision(10, 2)]
    public decimal? Costo { get; set; }

    [ForeignKey("IdVehiculo")]
    [InverseProperty("Mantenimientos")]
    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;
}
