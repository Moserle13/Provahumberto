using System.ComponentModel.DataAnnotations;

namespace LanchesApi.Models
{
    public class Lanche
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string NomeProfessor { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Curso { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime DataLanche { get; set; }

        [Required]
        public string Descricao { get; set; } = string.Empty;

        [Required]
        public bool LanchePago { get; set; } = false;
    }
}
