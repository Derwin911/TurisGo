using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("vehiculos")]
[Index("Placa", Name = "Placa", IsUnique = true)]
public partial class Vehiculo
{
    [Key]
    public int IdVehiculo { get; set; }

    [StringLength(15)]
    public string Placa { get; set; } = null!;

    [StringLength(50)]
    public string Marca { get; set; } = null!;

    [StringLength(50)]
    public string Modelo { get; set; } = null!;

    public int Año { get; set; }

    public int Capacidad { get; set; }

    [Column(TypeName = "enum('Disponible','Reservado','Mantenimiento')")]
    public string Estado { get; set; } = null!;

    [InverseProperty("IdVehiculoNavigation")]
    public virtual ICollection<Mantenimiento> Mantenimientos { get; set; } = new List<Mantenimiento>();

    [InverseProperty("IdVehiculoNavigation")]
    public virtual ICollection<Viaje> Viajes { get; set; } = new List<Viaje>();
}
