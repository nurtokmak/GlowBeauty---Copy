using System.ComponentModel.DataAnnotations;

namespace GlowBeauty.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public string ServiceName { get; set; } = "";

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public string Time { get; set; } = "";
    }
}