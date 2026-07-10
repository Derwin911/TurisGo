using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("usuarios")]
[Index("Cedula", Name = "Cedula", IsUnique = true)]
[Index("Correo", Name = "Correo", IsUnique = true)]
[Index("IdRol", Name = "FK_Usuarios_Roles")]
public partial class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [StringLength(100)]
    public string Nombre { get; set; } = null!;

    [StringLength(100)]
    public string Apellido { get; set; } = null!;

    [StringLength(20)]
    public string Cedula { get; set; } = null!;

    [StringLength(20)]
    public string? Telefono { get; set; }

    [StringLength(120)]
    public string Correo { get; set; } = null!;

    [StringLength(255)]
    public string Password { get; set; } = null!;

    [Required]
    public bool? Activo { get; set; }

    public int IdRol { get; set; }

    [ForeignKey("IdRol")]
    [InverseProperty("Usuarios")]
    public virtual Role IdRolNavigation { get; set; } = null!;

    [InverseProperty("IdUsuarioNavigation")]
    public virtual ICollection<Notificacione> Notificaciones { get; set; } = new List<Notificacione>();

    [InverseProperty("IdClienteNavigation")]
    public virtual ICollection<Reservacione> Reservaciones { get; set; } = new List<Reservacione>();

    [InverseProperty("IdChoferNavigation")]
    public virtual ICollection<Viaje> Viajes { get; set; } = new List<Viaje>();
}
