// ViewModels/LoginViewModel.cs

using System.ComponentModel.DataAnnotations;

namespace Inventory_Management_System.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}