using System.ComponentModel.DataAnnotations;

namespace ExchangeApp.Shared.DTOs
{
    
    public class UserDTO
    {
        [Required(ErrorMessage = "Поле обязательно")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Поле обязательно"), 
        Compare(nameof(Password), ErrorMessage = "Пароли не совпадают")]
        public string ConfirmPassword { get; set; } = string.Empty;
        [Required(ErrorMessage = "Поле обязательно"), RegularExpression(@"^\d{11}$", ErrorMessage = "Неверный номер телефона")]
        public string Phone { get; set; } = string.Empty;
        [Required(ErrorMessage = "Поле обязательно"), MinLength(8, ErrorMessage = "Минимум 8 символов")]
        public string Password { get; set; } = string.Empty;

        public DateOnly RegistrationDate { get; set; }

        public string? PhotoUrl { get; set; }
    }
    
}
