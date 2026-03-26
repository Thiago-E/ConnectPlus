using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConnectPlus.Models;

[Table("TipoContato")]
public partial class TipoContato
{
    [StringLength(100)]
    [Unicode(false)]
    public string Titulo { get; set; } = null!;

    [Key]
    public Guid IdTipoContato { get; set; }

    [InverseProperty("IdTipocontatoNavigation")]
    public virtual ICollection<Contato> Contatos { get; set; } = new List<Contato>();
}
