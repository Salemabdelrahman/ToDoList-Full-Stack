using System.ComponentModel.DataAnnotations;

namespace TodoList.Api.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string Email { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string PhoneNumber { get; set; }
        [Required]
        public string Password { get; set; }
    }

}
