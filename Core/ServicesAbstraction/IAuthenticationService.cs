using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared.Authentication;

namespace ServicesAbstraction
{
    public interface IAuthenticationService
    {

        // Login (LoginRequest{string email , string Password})
        // => UserResponse {string Token , string Email , string DisplayName}
        Task<UserResponse> LoginAsync(LoginRequest request);

        // Register (RegisterRequest{string email , string UserName , string Password , string DisplayName })
        // => UserResponse {string Token , string Email , string DisplayName}
        Task<UserResponse> RegisterAsync(RegisterRequest request);

        // CheckEmail(string email) => bool
        Task<bool> CheckEmailAsync(string email);

        // GetCurrentUserAddress() => AddresDTO
        Task<AddressDTO> GetUserAddressAsync(string email);

        // UpdateCurrentUserAddress( AddresDTO ) => AddresDTO
        Task<AddressDTO> UpdateUserAddressAsync(AddressDTO addressDTO, string email);

        // GetCurrentUser()
        //  => UserResponse {string Token , string Email , string DisplayName}
        Task<UserResponse> GetUserByEmailAsync(string email);
    }
}
