using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EasyVault.Domain.Dto.Auth
{
    public class LoginResponseDto
    {
        public string Role { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
