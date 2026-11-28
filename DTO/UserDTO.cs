using Entity;
using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public record UserDtoRegister(
        [Required] string FirstName,
        [Required] string LastName, 
        [EmailAddress,Required] string Email, 
        [Required] string Password
        );
    public record UserDto(
        string FirstName,
        string LastName,
        string Email,
        int Id
        );
    public record UserDtoLogin(
        [Required] string Email,
        [Required] string Password
        );
}
