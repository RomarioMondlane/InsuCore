using InsuCore.Application.DTOs;

namespace InsuCore.Application.Models
{
    public class LoginResponse
    {
        public EmployeeDto employee { get; set; }
        public string acessToken { get; set; }
    }
}
