using FlowersStore.Application.DTOs;
using FlowersStore.Application.Services;
using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Services
{
    [TestClass]
    public class AuthServiceTests
    {
        // Простой класс для хэширования паролей
        public static class TestPasswordHelper
        {
            public static string HashPassword(string password)
            {
                return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            }

            public static bool VerifyPassword(string password, string hash)
            {
                return HashPassword(password) == hash;
            }
        }

        // Простой тестовый репозиторий
        public class TestUserRepository
        {
            public List<User> Users { get; set; }
            public User CurrentUser { get; set; }

            public TestUserRepository()
            {
                Users = new List<User>();
            }

            public User GetByUsername(string username)
            {
                return Users.FirstOrDefault(u => u.Username == username && !u.IsDeleted);
            }

            public User GetByEmail(string email)
            {
                return Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            }

            public User GetById(int id)
            {
                return Users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
            }

            public void Add(User user)
            {
                user.Id = Users.Count + 1;
                user.CreatedAt = DateTime.Now;
                Users.Add(user);
            }

            public void Update(User user)
            {
                var existing = Users.FirstOrDefault(u => u.Id == user.Id);
                if (existing != null)
                {
                    existing.PasswordHash = user.PasswordHash;
                    existing.LastLoginAt = user.LastLoginAt;
                    existing.UpdatedAt = user.UpdatedAt;
                }
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        // Тестовый сервис
        public class TestAuthService
        {
            private TestUserRepository _userRepository;

            public TestAuthService(TestUserRepository userRepository)
            {
                _userRepository = userRepository;
            }

            public LoginResponseDto Login(LoginDto loginDto)
            {
                var user = _userRepository.GetByUsername(loginDto.Username);

                if (user == null)
                    throw new Exception("Неверное имя пользователя или пароль");

                if (!TestPasswordHelper.VerifyPassword(loginDto.Password, user.PasswordHash))
                    throw new Exception("Неверное имя пользователя или пароль");

                if (!user.IsActive)
                    throw new Exception("Пользователь заблокирован. Обратитесь к администратору.");

                user.LastLoginAt = DateTime.Now;
                _userRepository.Update(user);
                _userRepository.SaveChanges();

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

            public bool Register(RegisterDto registerDto)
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
                    PasswordHash = TestPasswordHelper.HashPassword(registerDto.Password),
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

            public bool ChangePassword(ChangePasswordDto changePasswordDto, int userId)
            {
                var user = _userRepository.GetById(userId);
                if (user == null)
                    throw new Exception("Пользователь не найден");

                if (!TestPasswordHelper.VerifyPassword(changePasswordDto.OldPassword, user.PasswordHash))
                    throw new Exception("Неверный старый пароль");

                if (changePasswordDto.NewPassword != changePasswordDto.ConfirmNewPassword)
                    throw new Exception("Новые пароли не совпадают");

                user.PasswordHash = TestPasswordHelper.HashPassword(changePasswordDto.NewPassword);
                user.UpdatedAt = DateTime.Now;

                _userRepository.Update(user);
                return _userRepository.SaveChanges() > 0;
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

        private TestUserRepository _userRepository;
        private TestAuthService _service;

        [TestInitialize]
        public void Setup()
        {
            _userRepository = new TestUserRepository();
            _service = new TestAuthService(_userRepository);

            // Добавляем тестовых пользователей
            _userRepository.Add(new User
            {
                Id = 1,
                Username = "testadmin",
                PasswordHash = TestPasswordHelper.HashPassword("admin123"),
                Email = "admin@test.com",
                FullName = "Тестовый Администратор",
                Role = UserRole.Администратор,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            _userRepository.Add(new User
            {
                Id = 2,
                Username = "testmanager",
                PasswordHash = TestPasswordHelper.HashPassword("manager123"),
                Email = "manager@test.com",
                FullName = "Тестовый Менеджер",
                Role = UserRole.Менеджер,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            _userRepository.Add(new User
            {
                Id = 3,
                Username = "testworker",
                PasswordHash = TestPasswordHelper.HashPassword("worker123"),
                Email = "worker@test.com",
                FullName = "Тестовый Кладовщик",
                Role = UserRole.Кладовщик,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            _userRepository.Add(new User
            {
                Id = 4,
                Username = "testviewer",
                PasswordHash = TestPasswordHelper.HashPassword("viewer123"),
                Email = "viewer@test.com",
                FullName = "Тестовый Наблюдатель",
                Role = UserRole.Наблюдатель,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            _userRepository.Add(new User
            {
                Id = 5,
                Username = "inactiveuser",
                PasswordHash = TestPasswordHelper.HashPassword("inactive123"),
                Email = "inactive@test.com",
                FullName = "Неактивный пользователь",
                Role = UserRole.Наблюдатель,
                IsActive = false,
                CreatedAt = DateTime.Now
            });
        }

        [TestMethod]
        public void Test_Login_ValidAdminCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "testadmin",
                Password = "admin123"
            };

            // Act
            var result = _service.Login(loginDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("testadmin", result.Username);
            Assert.AreEqual("Администратор", result.RoleName);
        }

        [TestMethod]
        public void Test_Login_ValidManagerCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "testmanager",
                Password = "manager123"
            };

            // Act
            var result = _service.Login(loginDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("testmanager", result.Username);
            Assert.AreEqual("Менеджер", result.RoleName);
        }

        [TestMethod]
        public void Test_Login_ValidWorkerCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "testworker",
                Password = "worker123"
            };

            // Act
            var result = _service.Login(loginDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("testworker", result.Username);
            Assert.AreEqual("Кладовщик", result.RoleName);
        }

        [TestMethod]
        public void Test_Login_ValidViewerCredentials_ReturnsLoginResponse()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "testviewer",
                Password = "viewer123"
            };

            // Act
            var result = _service.Login(loginDto);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual("testviewer", result.Username);
            Assert.AreEqual("Наблюдатель", result.RoleName);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Login_InvalidPassword_ThrowsException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "testadmin",
                Password = "wrongpassword"
            };

            // Act
            _service.Login(loginDto);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Login_NonExistingUser_ThrowsException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "nonexisting",
                Password = "password"
            };

            // Act
            _service.Login(loginDto);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Login_InactiveUser_ThrowsException()
        {
            // Arrange
            var loginDto = new LoginDto
            {
                Username = "inactiveuser",
                Password = "inactive123"
            };

            // Act
            _service.Login(loginDto);
        }

        [TestMethod]
        public void Test_Register_ValidUser_ReturnsTrue()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "newtestuser",
                Email = "newtest@test.com",
                Password = "newpass123",
                ConfirmPassword = "newpass123",
                FullName = "Новый Тестовый Пользователь"
            };

            // Act
            var result = _service.Register(registerDto);

            // Assert
            Assert.IsTrue(result);
            Assert.IsFalse(_service.IsUsernameAvailable("newtestuser"));
            Assert.IsFalse(_service.IsEmailAvailable("newtest@test.com"));
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Register_ExistingUsername_ThrowsException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "testadmin",
                Email = "unique@test.com",
                Password = "pass123",
                ConfirmPassword = "pass123"
            };

            // Act
            _service.Register(registerDto);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Register_ExistingEmail_ThrowsException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "uniquename",
                Email = "admin@test.com",
                Password = "pass123",
                ConfirmPassword = "pass123"
            };

            // Act
            _service.Register(registerDto);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_Register_PasswordMismatch_ThrowsException()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Username = "newuser",
                Email = "new@test.com",
                Password = "pass123",
                ConfirmPassword = "pass456",
                FullName = "Новый Пользователь"
            };

            // Act
            _service.Register(registerDto);
        }

        [TestMethod]
        public void Test_IsUsernameAvailable_Available_ReturnsTrue()
        {
            // Act
            var result = _service.IsUsernameAvailable("availablename");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_IsUsernameAvailable_NotAvailable_ReturnsFalse()
        {
            // Act
            var result = _service.IsUsernameAvailable("testadmin");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_IsEmailAvailable_Available_ReturnsTrue()
        {
            // Act
            var result = _service.IsEmailAvailable("newemail@test.com");

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void Test_IsEmailAvailable_NotAvailable_ReturnsFalse()
        {
            // Act
            var result = _service.IsEmailAvailable("admin@test.com");

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void Test_ChangePassword_ValidCredentials_ReturnsTrue()
        {
            // Arrange
            var user = _userRepository.GetByUsername("testadmin");
            Assert.IsNotNull(user);

            var changePasswordDto = new ChangePasswordDto
            {
                OldPassword = "admin123",
                NewPassword = "newpass456",
                ConfirmNewPassword = "newpass456"
            };

            // Act
            var result = _service.ChangePassword(changePasswordDto, user.Id);

            // Assert
            Assert.IsTrue(result);

            // Проверяем, что можно войти с новым паролем
            var loginDto = new LoginDto
            {
                Username = "testadmin",
                Password = "newpass456"
            };
            var loginResult = _service.Login(loginDto);
            Assert.IsNotNull(loginResult);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_ChangePassword_WrongOldPassword_ThrowsException()
        {
            // Arrange
            var user = _userRepository.GetByUsername("testadmin");
            Assert.IsNotNull(user);

            var changePasswordDto = new ChangePasswordDto
            {
                OldPassword = "wrongpassword",
                NewPassword = "newpass456",
                ConfirmNewPassword = "newpass456"
            };

            // Act
            _service.ChangePassword(changePasswordDto, user.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_ChangePassword_NewPasswordMismatch_ThrowsException()
        {
            // Arrange
            var user = _userRepository.GetByUsername("testadmin");
            Assert.IsNotNull(user);

            var changePasswordDto = new ChangePasswordDto
            {
                OldPassword = "admin123",
                NewPassword = "newpass456",
                ConfirmNewPassword = "different"
            };

            // Act
            _service.ChangePassword(changePasswordDto, user.Id);
        }

        [TestMethod]
        [ExpectedException(typeof(Exception))]
        public void Test_ChangePassword_UserNotFound_ThrowsException()
        {
            // Arrange
            var changePasswordDto = new ChangePasswordDto
            {
                OldPassword = "admin123",
                NewPassword = "newpass456",
                ConfirmNewPassword = "newpass456"
            };

            // Act
            _service.ChangePassword(changePasswordDto, 999);
        }
    }
}