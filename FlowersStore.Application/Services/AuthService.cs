using FlowersStore.Application.DTOs;
using FlowersStore.Application.Helpers;  // ← Добавь это
using FlowersStore.Application.Interfaces;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using FlowersStore.Infrastructure.Data;
using FlowersStore.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlowersStore.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService()
        {
            var context = new AppDbContext();
            _userRepository = new UserRepository(context);
        }

        public LoginResponseDto Login(LoginDto loginDto)
        {
            try
            {
                var user = _userRepository.GetByUsername(loginDto.Username);

                if (user == null)
                    throw new Exception("Неверное имя пользователя или пароль");

                // Проверяем пароль - используем PasswordHelper
                if (!PasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
                    throw new Exception("Неверное имя пользователя или пароль");

                if (!user.IsActive)
                    throw new Exception("Пользователь заблокирован. Обратитесь к администратору.");

                user.LastLoginAt = DateTime.Now;
                _userRepository.Update(user);
                _userRepository.SaveChanges();

                CurrentUser.Id = user.Id;
                CurrentUser.Username = user.Username;
                CurrentUser.FullName = user.FullName;
                CurrentUser.Role = user.Role.ToString();

                return new LoginResponseDto
                {
                    Id = user.Id,
                    Username = user.Username,
                    FullName = user.FullName,
                    Role = user.Role.ToString(),
                    RoleName = GetRoleName(user.Role),
                    LoginTime = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка входа: {ex.Message}");
            }
        }

        public bool Register(RegisterDto registerDto)
        {
            try
            {
                if (_userRepository.GetByUsername(registerDto.Username) != null)
                    throw new Exception("Пользователь с таким логином уже существует");

                if (_userRepository.GetByEmail(registerDto.Email) != null)
                    throw new Exception("Пользователь с таким email уже существует");

                if (registerDto.Password != registerDto.ConfirmPassword)
                    throw new Exception("Пароли не совпадают");

                var user = new User
                {
                    Username = registerDto.Username,
                    PasswordHash = PasswordHelper.HashPassword(registerDto.Password), // Используем PasswordHelper
                    Email = registerDto.Email,
                    FullName = registerDto.FullName,
                    Phone = registerDto.Phone,
                    Role = UserRole.Наблюдатель,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                _userRepository.Add(user);
                return _userRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка регистрации: {ex.Message}");
            }
        }

        public bool ChangePassword(ChangePasswordDto changePasswordDto, int userId)
        {
            try
            {
                var user = _userRepository.GetById(userId);
                if (user == null)
                    throw new Exception("Пользователь не найден");

                if (!PasswordHelper.VerifyPassword(changePasswordDto.OldPassword, user.PasswordHash))
                    throw new Exception("Неверный старый пароль");

                if (changePasswordDto.NewPassword != changePasswordDto.ConfirmNewPassword)
                    throw new Exception("Новые пароли не совпадают");

                user.PasswordHash = PasswordHelper.HashPassword(changePasswordDto.NewPassword);
                user.UpdatedAt = DateTime.Now;

                _userRepository.Update(user);
                return _userRepository.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка смены пароля: {ex.Message}");
            }
        }

        public void Logout()
        {
            CurrentUser.Clear();
        }

        public UserInfoDto GetCurrentUserInfo()
        {
            if (!CurrentUser.IsLoggedIn)
                return null;

            var user = _userRepository.GetById(CurrentUser.Id);
            if (user == null)
                return null;

            return new UserInfoDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Phone = user.Phone,
                Role = user.Role.ToString(),
                IsActive = user.IsActive,
                LastLoginAt = user.LastLoginAt,
                CreatedAt = user.CreatedAt
            };
        }

        public bool IsUsernameAvailable(string username)
        {
            return _userRepository.GetByUsername(username) == null;
        }

        public bool IsEmailAvailable(string email)
        {
            return _userRepository.GetByEmail(email) == null;
        }

        private string GetRoleName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Администратор:
                    return "Администратор";
                case UserRole.Кладовщик:
                    return "Кладовщик";
                case UserRole.Менеджер:
                    return "Менеджер";
                case UserRole.Наблюдатель:
                    return "Наблюдатель";
                default:
                    return "Пользователь";
            }
        }
    }
}