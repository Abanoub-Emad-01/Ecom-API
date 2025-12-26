using Ecom.Models.DTOs.AccountDTOs.LoginDTOs;
using Ecom.Models.DTOs.AccountDTOs.RegisterDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Interfaces
{
    public interface IAccountService
    {
        Task<RegisterResponseDTO?> RegisterAsync(RegisterRequestDTO dto);
        Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO dto);

    }
}
