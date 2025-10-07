using System.ComponentModel.DataAnnotations;

namespace Company.G02.PL.Dto
{
    public class SignUpDto
    {
        [Required(ErrorMessage = "UserName Is Required !!")] // Validations
        public string UserName { get; set; }
        
        [Required(ErrorMessage = "FirstName Is Required !!")] 
        public string FirstName { get; set; }

        [Required(ErrorMessage = "LastName Is Required !!")] 
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email Is Required !!")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password Is Required !!")]
        [DataType(DataType.Password)] // *****
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password Is Required !!")]
        [DataType(DataType.Password)] // *****
        [Compare(nameof(Password), ErrorMessage ="Confirm password dose not match the Password !!")]
        public string ConfirmPassword { get; set; }
        public bool IsAgree { get; set; }
    }
}
