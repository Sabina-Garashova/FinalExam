using FinalExam.Model.BaseEntity;
using System.ComponentModel.DataAnnotations;

namespace FinalExam.Model
{
    public class Game: Base
    {
        public string Image { get; set; }
        [MinLength(4,ErrorMessage ="Qisadir")]
        [MaxLength(12,ErrorMessage ="Uzundur")]
        public string Definiton { get; set; }
        [MinLength(4, ErrorMessage = "Qisadir")]
        [MaxLength(12, ErrorMessage = "Uzundur")]
        public string Name { get; set; }
        [MinLength(1, ErrorMessage = "Qisadir")]
        [MaxLength(2, ErrorMessage = "Uzundur")]
        public string Price { get; set; }
    }
}
