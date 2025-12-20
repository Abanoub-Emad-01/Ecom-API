using Ecom.Core.Entities;
using Ecom.Models.DTOs.AccountDTOs.LoginDTOs;
using Ecom.Models.DTOs.AccountDTOs.RegisterDTOs;
using Ecom.Service.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AccountService(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public async Task<RegisterResponseDTO> RegisterAsync(RegisterRequestDTO dto)
        {
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("User with this email already exists.");

            var newUser = new ApplicationUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FullName = dto.FullName,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            IdentityResult result = await _userManager.CreateAsync(newUser, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors));

            return new RegisterResponseDTO
            {
                UserId = newUser.Id,
                FullName = newUser.FullName,
                UserName = newUser.UserName,
                Email = newUser.Email
            };


        }

        public async Task<LoginResponseDTO> LoginAsync(LoginRequestDTO dto)
        {
            ApplicationUser userFromDb = await _userManager.FindByNameAsync(dto.UserNameOrEmail);
            if(userFromDb == null || !userFromDb.IsActive || userFromDb.IsDeleted)
                throw new Exception("Invalid credentials.");

            bool found = await _userManager.ChangePasswordAsync(
                userFromDb,
                dto.Password
                );

            if (found == true)
            {

            }

            #region GenerateJwtToken


            #endregion



            return new LoginResponseDTO
            {
                Token = token,
                UserId = userFromDb.Id,
                UserName = userFromDb.UserName,
                Email = userFromDb.Email
            };


        }

        private string GenerateJwtToken(ApplicationUser user)
        {
            var user_claims = new List<Claim>();

            user_claims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
            user_claims.Add(new Claim(ClaimTypes.NameIdentifier,userfromd));




        }



    }
}