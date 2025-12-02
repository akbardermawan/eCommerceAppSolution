
using AutoMapper;
using eCommerceApp.Application.DTOs;
using eCommerceApp.Application.DTOs.Identity;
using eCommerceApp.Application.Services.Interfaces.Authentication;
using eCommerceApp.Application.Services.Interfaces.Logging;
using eCommerceApp.Application.Validations;
using eCommerceApp.Domain.Entities.Identity;
using eCommerceApp.Domain.Interfaces.Authentication;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace eCommerceApp.Application.Services.Implementations.Authentication
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ITokenManagement _tokenManagement;
        private readonly IUserManagement _userManagement;
        private readonly IRoleManagement _roleManagement;
        private readonly IAppLogger<AuthenticationService> _logger;
        private readonly IMapper _mapper;
        private readonly IValidator<CreateUser> _createUserValidator;
        private readonly IValidator<LoginUser> _loginUserValidator;
        private readonly IValidationService _validationService;

        public AuthenticationService(ITokenManagement tokenManagement,
            IUserManagement userManagement, IRoleManagement roleManagement,
            IAppLogger<AuthenticationService> logger, IMapper mapper,
            IValidator<CreateUser> createUserValidator, IValidator<LoginUser> loginUserValidator,
            IValidationService validationService)
        {
            _tokenManagement = tokenManagement;
            _userManagement = userManagement;
            _roleManagement = roleManagement;
            _logger = logger;
            _mapper = mapper;
            _createUserValidator = createUserValidator;
            _loginUserValidator = loginUserValidator;
            _validationService = validationService;
        }

        public async Task<ServiceResponse> CreateUser(CreateUser user)
        {
            // 1. Validasi DTO (FluentValidation)
            var validationResult = await _validationService.ValidateAsync(user, _createUserValidator);
            if (!validationResult.Success)
            {
                return validationResult;
            }

            // 2. Mapping DTO → Entity AppUser
            var mappedModel = _mapper.Map<AppUser>(user);
            mappedModel.UserName = user.Email;

            // 3. Create user pakai UserManager (via IUserManagement)
            var result = await _userManagement.CreateUser(mappedModel, user.Password);


            if (result == null || !result.Succeeded) // karena result itu bool
            {
                return new ServiceResponse
                {
                    Success = false,
                    Message = result == null
                     ? "Gagal membuat user"
                     : string.Join("; ", result.Errors.Select(e => e.Description))
                };
            }

            // 4. Ambil kembali user dari DB
            var createdUser = await _userManagement.GetUserByEmail(user.Email);
            if (createdUser == null)
            {
                return new ServiceResponse { Success = false, Message = "User could not be retrieved after creation." };
            }


            // 5. Tentukan role pertama "Admin", sisanya "User"
            var users = await _userManagement.GetAllUsers();
            var role = users.Count() > 1 ? "User" : "Admin";

            bool assignedResult = await _roleManagement.AddUserToRole(createdUser, role);

            if (!assignedResult)
            {
                int removeUserResult = await _userManagement.RemoveUserByEmail(user.Email);
                if (removeUserResult <= 0)
                {
                    _logger.LogError(
                        new Exception($"User with Email {createdUser.Email} could not be removed after role assignment failure"),
                        "User could not be assigned a role"
                    );

                    return new ServiceResponse { Success = false, Message = "Error occurred while creating account" };
                }
            }


            // 6. Sukses
            return new ServiceResponse { Success = true, Message = "Account created!" };
        }



        public async Task<LoginResponse> LoginUser(LoginUser user)
        {
            // 1. Validasi DTO
            var validationResult = await _validationService.ValidateAsync(user, _loginUserValidator);
            if (!validationResult.Success)
            {
                return new LoginResponse(Message: validationResult.Message);
            }

            // 2. Cek kredensial via UserManagement
            bool loginResult = await _userManagement.Login(user.Email, user.Password);
            if (!loginResult)
            {
                return new LoginResponse(Message: "Email not found or invalid credentials");
            }

            // 3. Ambil user dari DB
            var appUser = await _userManagement.GetUserByEmail(user.Email);
            if (appUser is null || string.IsNullOrEmpty(appUser.Email))
            {
                return new LoginResponse(Message: "User not found");
            }

            // 4. Ambil klaim untuk JWT
            var claims = await _userManagement.GetUserClaims(appUser.Email);

            // 5. Generate JWT & RefreshToken
            string jwtToken = _tokenManagement.GenerateToken(claims);
            // 
            string refreshToken = await _tokenManagement.GetRefreshToken();

            // 6. Simpan refresh token
            int saveTokenResult = await _tokenManagement.AddRefreshToken(appUser.Id, refreshToken);
            if (saveTokenResult <= 0)
            {
                return new LoginResponse(Message: "Internal error occurred while authentication");
            }

            // 7. Sukses
            return new LoginResponse(
                Success: true,
                Message: "Login successful",
                Token: jwtToken,
                RefreshToken: refreshToken
            );

        }


        public async Task<LoginResponse> ReviewToken(string refreshToken)
        {
            bool validateTokenResult = await _tokenManagement.ValidateRefreshToken(refreshToken);
            if (!validateTokenResult)
            {
                return new LoginResponse(Message: "Invalid or expired refresh token");
            }

            string userId = await _tokenManagement.GetUserIdByRefreshToken(refreshToken);
            AppUser? user = await _userManagement.GetUserById(userId);
            if (user == null)
            {
                return new LoginResponse(Message: "User not found");
            }

            var claims = await _userManagement.GetUserClaims(user.Email!);

            string newJwtToken = _tokenManagement.GenerateToken(claims);
            string newRefreshToken = await _tokenManagement.GetRefreshToken();

            // Revoke old token
            await _tokenManagement.RemoveRefreshToken(refreshToken);

            // Save new token
            await _tokenManagement.AddRefreshToken(userId, newRefreshToken);

            return new LoginResponse(
                Success: true,
                Message: "Token refreshed",
                Token: newJwtToken,
                RefreshToken: newRefreshToken
            );


        }
    }
}
