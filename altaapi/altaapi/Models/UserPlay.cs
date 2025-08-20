using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace altaapi.Models;

[Table("UserPlay")]
public partial class UserPlay
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    public int GameId { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime PlayDate { get; set; }

    public int Score { get; set; }

    [ForeignKey("GameId")]
    [InverseProperty("UserPlays")]
    public virtual Game Game { get; set; } = null!;

    [ForeignKey("UserId")]
    [InverseProperty("UserPlays")]
    public virtual User User { get; set; } = null!;
}
