using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ConnectPlus.Models;

[Table("Contato")]
public partial class Contato
{
    [Column("NOME")]
    [StringLength(255)]
    [Unicode(false)]
    public string Nome { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string FormaContato { get; set; } = null!;

    [StringLength(250)]
    [Unicode(false)]
    public string Imagem { get; set; } = null!;

    [Key]
    public Guid IdContato { get; set; }

    public Guid? IdTipocontato { get; set; }

    [ForeignKey("IdTipocontato")]
    [InverseProperty("Contatos")]
    public virtual TipoContato? IdTipocontatoNavigation { get; set; }
}
