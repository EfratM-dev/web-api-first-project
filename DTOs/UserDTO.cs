using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record ToUserDTO(int Id,string Email,string FirstName,string LastName);
    //FromUserDTO carries a Password: make sure it is only used as a request DTO (sign-up or update) and is never returned to the client
    public record FromUserDTO([Required, EmailAddress]string Email,[Required]string FirstName,[Required]string LastName, [Required] string Password);
    public record LoginUserDTO([Required] string Email, [Required] string Password);
}