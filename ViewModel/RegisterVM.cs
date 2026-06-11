using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModel
{
    public class RegisterVM
    {
        [MinLength(3,ErrorMessage ="Qisadir")]
        [MaxLength(10,ErrorMessage ="Uzundur")]
        public string Name { get; set; }
        [MinLength(5, ErrorMessage = "Qisadir")]
        [MaxLength(15, ErrorMessage = "Uzundur")]

        public string SurName { get; set; }
        [MinLength(5, ErrorMessage = "Qisadir")]
        [MaxLength(15, ErrorMessage = "Uzundur")]
        public string UserName { get; set; }
        [MinLength(8, ErrorMessage = "Qisadir")]
        [MaxLength(17, ErrorMessage = "Uzundur")]
        public string Email { get; set; }
        [MinLength(8, ErrorMessage = "Qisadir")]
        [MaxLength(17, ErrorMessage = "Uzundur")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }
    }
}
