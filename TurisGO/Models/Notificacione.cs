using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace TurisGO.Models;

[Table("notificaciones")]
[Index("IdUsuario", Name = "FK_Notificacion_Usuario")]
public partial class Notificacione
{
    [Key]
    public int IdNotificacion { get; set; }

    public int IdUsuario { get; set; }

    [StringLength(255)]
    public string Mensaje { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? Fecha { get; set; }

    public bool? Leida { get; set; }

    [ValidateNever]
    [ForeignKey("IdUsuario")]
    [InverseProperty("Notificaciones")]
    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
