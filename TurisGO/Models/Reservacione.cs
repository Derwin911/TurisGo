using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TurisGO.Models;

[Table("reservaciones")]
[Index("IdCliente", Name = "FK_Reservacion_Cliente")]
[Index("IdDestino", Name = "FK_Reservacion_Destino")]
public partial class Reservacione
{
    [Key]
    public int IdReservacion { get; set; }

    public int IdCliente { get; set; }

    public int IdDestino { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime FechaReserva { get; set; }

    public DateOnly FechaViaje { get; set; }

    public int CantidadPasajeros { get; set; }

    [Column(TypeName = "enum('Pendiente','En Revision','Confirmada','Cancelada','Finalizada')")]
    public string Estado { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Observaciones { get; set; }

    [ValidateNever]
    [ForeignKey("IdCliente")]
    [InverseProperty("Reservaciones")]
    public virtual Usuario IdClienteNavigation { get; set; } = null!;

    [ValidateNever]
    [ForeignKey("IdDestino")]
    [InverseProperty("Reservaciones")]
    public virtual Destino IdDestinoNavigation { get; set; } = null!;

    [InverseProperty("IdReservacionNavigation")]
    public virtual ICollection<Viaje> Viajes { get; set; } = new List<Viaje>();
}
