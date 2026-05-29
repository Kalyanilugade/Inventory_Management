// ViewModels/RegisterViewModel.cs

using System.ComponentModel.DataAnnotations;

namespace Inventory_Management_System.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}