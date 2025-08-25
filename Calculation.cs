using System.ComponentModel.DataAnnotations;
namespace KalkulatorAPI;

public class Calculation
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(500)]
    public string Expression { get; set; }

    [StringLength(100)]
    public string Result { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
