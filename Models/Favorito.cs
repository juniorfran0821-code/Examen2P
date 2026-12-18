using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PrimeVideoApp.Models
{
    /// <summary>
    /// Entidad Code First — registra contenido audiovisual marcado como favorito por un usuario.
    /// </summary>
    public class Favorito
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int ContentId { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
    }
}
