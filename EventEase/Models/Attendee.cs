using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class RegistrationModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 50 caracteres.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Por favor, introduce una dirección de correo válida.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Por favor, introduce un número de teléfono válido.")]
        public string Phone { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public bool SubscribeNewsletter { get; set; }
    }

    public class Attendee
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int EventId { get; set; }
    }
}
