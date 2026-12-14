using System.ComponentModel.DataAnnotations;

namespace CasoEstudio2.Models
{
    public class CasasModel
    {
        [Range(typeof(long), "1", "9223372036854775807",
            ErrorMessage = "Debe seleccionar una casa.")]
        public long IdCasa { get; set; }

        public string? DescripcionCasa { get; set; }

        public decimal PrecioCasa { get; set; }

        [Required(ErrorMessage = "Debe ingresar el nombre del usuario.")]
        [StringLength(30,
            ErrorMessage = "El nombre no puede superar los 30 caracteres.")]
        public string? UsuarioAlquiler { get; set; }

        public DateTime? FechaAlquiler { get; set; }

        public string? Estado { get; set; }
    }
}