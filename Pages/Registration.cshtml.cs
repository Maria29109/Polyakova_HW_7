using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Polyakova_HW_7.Pages
{
    public class AuthData
    {
        [MinLength(3, ErrorMessage = "Имя пользователя должно содержать хотя бы 3 символа")]
        [MaxLength(64)]
        public required string FirstName { get; set; }

        public string? LastName { get; set; }

        [DataType(DataType.EmailAddress)]
        [RegularExpression("^\\w+\\@\\w+\\.\\w+$")]
        public required string Email { get; set; }

        [DataType(DataType.PhoneNumber)]
        [RegularExpression("[\\+78]\\d{10}")]
        public string? PhoneNumber { get; set; }

        [DataType(DataType.Password)]
        public required string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare(nameof(Password))]
        public required string ConfirmedPassword { get; set; }
    }

   
    public class RegistrationModel : PageModel
    {
        [BindProperty]
        public AuthData? AuthData { get; set; }

        public string? Message { get; private set; }

        public void OnPost()
        {
            if (!ModelState.IsValid)
                return;

            Message = $"Пользователь с именем '{AuthData?.FirstName}' успешно зарегистрирован!";
        }
    }
}
