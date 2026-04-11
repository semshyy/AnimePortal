using System.ComponentModel.DataAnnotations;

namespace AnimePortal.ViewModels
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Ad mütləqdir")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Soyad mütləqdir")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email mütləqdir"), EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Şifrə mütləqdir"), DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password), Compare("Password", ErrorMessage = "Şifrələr uyğun gəlmir")]
       
        public string? ConfirmPassword { get; set; }
    }
}
