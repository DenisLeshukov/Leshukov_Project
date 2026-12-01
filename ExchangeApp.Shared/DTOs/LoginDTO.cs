using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExchangeApp.Shared.DTOs
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Поле обязательно"), RegularExpression(@"^\d{11}$", ErrorMessage = "Неверный номер телефона")]
        public string Phone { get; set; } = string.Empty;
        [Required(ErrorMessage = "Поле обязательно"), MinLength(8, ErrorMessage = "Минимум 8 символов")]
        public string Password { get; set; } = string.Empty;
    }
}
