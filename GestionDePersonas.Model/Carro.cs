using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionDePersonas.Model
{
    [Table("Carro")]
    public class Carro
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "El campo Placa es requerido")]
        public string Placa { get; set; }
        [Required(ErrorMessage = "El campo Modelo es requerido")]
        public string Modelo { get; set;}
        public Estado Estado { get; set; }
    }
}
