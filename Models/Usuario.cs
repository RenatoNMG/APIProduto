using System.ComponentModel.DataAnnotations;

namespace MinhaAPI.Models
{
    public class Usuario
    {

        public int id { get; set; }

        [Required(ErrorMessage = "Precisa do nome do usuario")]
        [StringLength(100, ErrorMessage = "maximo 100 caracter")]
        public string nome { get; set; }

        [Required(ErrorMessage = "Precisa do email do usuario")]
        [StringLength(100, ErrorMessage = "maximo 100 caracter")]
        public string email { get; set; }

        [Required(ErrorMessage = "Precisa da senha do usuario")]
        [StringLength(100, ErrorMessage = "senha muito grande")]
        [Range(0, int.MaxValue, ErrorMessage = "maximo 100 caracter")]

        public string idade{ get; set; }

        [Required(ErrorMessage = "precisa digitar o telefone")]
        [StringLength(15, ErrorMessage = "não pode ser maior")]

        public int telefone { get; set; }




    }
}
