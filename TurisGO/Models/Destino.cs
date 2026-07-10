using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("destinos")]
public partial class Destino
{
    [Key]
    public int IdDestino { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(50)]
    public string Provincia { get; set; } = null!;

    [Column(TypeName = "text")]
    public string? Descripcion { get; set; }

    [Precision(10, 2)]
    public decimal PrecioBase { get; set; }

    [InverseProperty("IdDestinoNavigation")]
    public virtual ICollection<Reservacione> Reservaciones { get; set; } = new List<Reservacione>();
}
