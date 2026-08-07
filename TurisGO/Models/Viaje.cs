using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TurisGO.Models;

[Table("viajes")]
[Index("IdChofer", Name = "FK_Viaje_Chofer")]
[Index("IdReservacion", Name = "FK_Viaje_Reservacion")]
[Index("IdVehiculo", Name = "FK_Viaje_Vehiculo")]
public partial class Viaje
{
    [Key]
    public int IdViaje { get; set; }

    public int IdReservacion { get; set; }

    public int IdVehiculo { get; set; }

    public int IdChofer { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaSalida { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? FechaLlegada { get; set; }

    [Column(TypeName = "enum('Programado','En Curso','Finalizado','Cancelado')")]
    public string? Estado { get; set; }

    [ValidateNever]
    [ForeignKey("IdChofer")]
    [InverseProperty("Viajes")]
    public virtual Usuario IdChoferNavigation { get; set; } = null!;

    [ValidateNever]
    [ForeignKey("IdReservacion")]
    [InverseProperty("Viajes")]
    public virtual Reservacione IdReservacionNavigation { get; set; } = null!;

    [ValidateNever]
    [ForeignKey("IdVehiculo")]
    [InverseProperty("Viajes")]
    public virtual Vehiculo IdVehiculoNavigation { get; set; } = null!;

    [InverseProperty("IdViajeNavigation")]
    public virtual ICollection<Incidente> Incidentes { get; set; } = new List<Incidente>();
}
