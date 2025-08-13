using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Polyakova_HW_7.Pages
{
    public class AuthorizationModel : PageModel
    {
        public class LoginData
        {
            [DataType(DataType.EmailAddress)]
            [RegularExpression("^\\w+\\@\\w+\\.\\w+$", ErrorMessage = "Некорректный формат email")]
            public required string Email { get; set; }

            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
            public required string Password { get; set; }

            [Display(Name = "Запомнить меня")]
            public bool RememberMe { get; set; }
        }

        [BindProperty]
        public LoginData? Input { get; set; }

        public string? ErrorMessage { get; private set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            
            ErrorMessage = "Неверный email или пароль";
            return Page();
        }
    }
}
