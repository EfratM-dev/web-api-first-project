using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record ToUserDTO(int Id,string Email,string FirstName,string LastName);
    public record FromUserDTO([Required, EmailAddress]string Email,[Required]string FirstName,[Required]string LastName, [Required] string Password);
    public record LoginUserDTO([Required] string Email, [Required] string Password);
}