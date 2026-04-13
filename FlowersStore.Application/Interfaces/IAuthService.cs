using FlowersStore.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Interfaces
{
    public interface IAuthService
    {
        LoginResponseDto Login(LoginDto loginDto);
        bool Register(RegisterDto registerDto);
        bool ChangePassword(ChangePasswordDto changePasswordDto, int userId);
        void Logout();
        UserInfoDto GetCurrentUserInfo();
        bool IsUsernameAvailable(string username);
        bool IsEmailAvailable(string email);
    }
}
