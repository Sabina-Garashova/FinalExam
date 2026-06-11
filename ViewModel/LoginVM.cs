using System.ComponentModel.DataAnnotations;

namespace FinalExam.ViewModel
{
    public class LoginVM
    {
        [MaxLength(256,ErrorMessage ="Uzundur")]
        public string UserNameOrEmail { get; set; }

        [DataType(DataType.Password)]
        public string Password { get; set; }
        public bool IsPersistent { get; set; }
    }
}
