using System;

namespace SchoolAPI_ADONET.DTOs
{
    public class UserDto
    {
        public string Name { get; set; } = string.Empty;
        public DateTime Dob { get; set; }
        public string Designation { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}