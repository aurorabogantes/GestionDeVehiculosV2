using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDePersonas.Model
{
    [Table("Vehiculo")]
    public class Vehiculo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Placa es requerido")]
        public string Placa { get; set; }

        [Required(ErrorMessage = "El campo Marca es requerido")]
        public string Marca { get; set; }

        [Required(ErrorMessage = "El campo Modelo es requerido")]
        public string Modelo { get; set; }

        [Display(Name = "Año")]
        [Required(ErrorMessage = "El campo Año es requerido")]
        public int Anio { get; set; }

        [Required(ErrorMessage = "El campo Color es requerido")]
        public string Color { get; set; }

        public Estado Estado { get; set; }
    }
}
