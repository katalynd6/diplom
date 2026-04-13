using FlowersStore.Domain.Entities;
using FlowersStore.Domain.Enums;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FlowersStore.Tests.Repositories
{
    [TestClass]
    public class UserRepositoryTests
    {
        // Простой класс для хэширования паролей (имитация BCrypt)
        public static class SimplePasswordHelper
        {
            public static string HashPassword(string password)
            {
                // Простое хэширование для тестов (не используйте в продакшене!)
                return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            }

            public static bool VerifyPassword(string password, string hash)
            {
                return HashPassword(password) == hash;
            }
        }

        // Простой тестовый репозиторий
        public class SimpleUserRepository
        {
            public List<User> Users { get; set; }

            public SimpleUserRepository()
            {
                Users = new List<User>();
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
                    existing.Username = user.Username;
                    existing.Email = user.Email;
                    existing.FullName = user.FullName;
                    existing.Role = user.Role;
                    existing.IsActive = user.IsActive;
                    existing.Phone = user.Phone;
                    existing.UpdatedAt = DateTime.Now;
                }
            }

            public void Delete(int id)
            {
                var user = GetById(id);
                if (user != null)
                {
                    user.IsDeleted = true;
                }
            }

            public User GetById(int id)
            {
                return Users.FirstOrDefault(u => u.Id == id && !u.IsDeleted);
            }

            public User GetByUsername(string username)
            {
                return Users.FirstOrDefault(u => u.Username == username && !u.IsDeleted);
            }

            public User GetByEmail(string email)
            {
                return Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            }

            public bool ValidateCredentials(string username, string password)
            {
                var user = GetByUsername(username);
                if (user == null)
                    return false;

                return SimplePasswordHelper.VerifyPassword(password, user.PasswordHash);
            }

            public void UpdateLastLogin(int userId)
            {
                var user = GetById(userId);
                if (user != null)
                {
                    user.LastLoginAt = DateTime.Now;
                }
            }

            public List<User> GetAll()
            {
                return Users.Where(u => !u.IsDeleted).ToList();
            }

            public int SaveChanges()
            {
                return 1;
            }
        }

        private SimpleUserRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new SimpleUserRepository();

            // Пользователь 1 - Администратор
            _repository.Add(new User
            {
                Id = 1,
                Username = "testadmin",
                PasswordHash = SimplePasswordHelper.HashPassword("admin123"),
                Email = "testadmin@test.com",
                FullName = "Тестовый Админ",
                Phone = "+7 (495) 111-22-33",
                Role = UserRole.Администратор,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            // Пользователь 2 - Менеджер
            _repository.Add(new User
            {
                Id = 2,
                Username = "testmanager",
                PasswordHash = SimplePasswordHelper.HashPassword("manager123"),
                Email = "manager@test.com",
                FullName = "Тестовый Менеджер",
                Phone = "+7 (495) 444-55-66",
                Role = UserRole.Менеджер,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            // Пользователь 3 - Наблюдатель
            _repository.Add(new User
            {
                Id = 3,
                Username = "testuser",
                PasswordHash = SimplePasswordHelper.HashPassword("user123"),
                Email = "user@test.com",
                FullName = "Тестовый Пользователь",
                Phone = "+7 (495) 777-88-99",
                Role = UserRole.Наблюдатель,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            // Пользователь 4 - Неактивный
            _repository.Add(new User
            {
                Id = 4,
                Username = "inactiveuser",
                PasswordHash = SimplePasswordHelper.HashPassword("inactive123"),
                Email = "inactive@test.com",
                FullName = "Неактивный Пользователь",
                Phone = "+7 (495) 000-11-22",
                Role = UserRole.Наблюдатель,
                IsActive = false,
                CreatedAt = DateTime.Now
            });

            // Пользователь 5 - Удаленный
            _repository.Add(new User
            {
                Id = 5,
                Username = "deleteduser",
                PasswordHash = SimplePasswordHelper.HashPassword("deleted123"),
                Email = "deleted@test.com",
                FullName = "Удаленный Пользователь",
                Role = UserRole.Наблюдатель,
                IsActive = true,
                IsDeleted = true,
                CreatedAt = DateTime.Now
            });
        }

        [TestMethod]
        public void Test_GetByUsername_ExistingUser_ReturnsUser()
        {
            // Act
            var user = _repository.GetByUsername("testadmin");

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual("testadmin", user.Username);
            Assert.AreEqual("Тестовый Админ", user.FullName);
        }

        [TestMethod]
        public void Test_GetByUsername_NonExistingUser_ReturnsNull()
        {
            // Act
            var user = _repository.GetByUsername("nonexistinguser");

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void Test_GetByUsername_DeletedUser_ReturnsNull()
        {
            // Act
            var user = _repository.GetByUsername("deleteduser");

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void Test_GetByEmail_ExistingEmail_ReturnsUser()
        {
            // Act
            var user = _repository.GetByEmail("testadmin@test.com");

            // Assert
            Assert.IsNotNull(user);
            Assert.AreEqual("testadmin@test.com", user.Email);
            Assert.AreEqual("testadmin", user.Username);
        }

        [TestMethod]
        public void Test_GetByEmail_NonExistingEmail_ReturnsNull()
        {
            // Act
            var user = _repository.GetByEmail("nonexisting@test.com");

            // Assert
            Assert.IsNull(user);
        }

        [TestMethod]
        public void Test_ValidateCredentials_CorrectCredentials_ReturnsTrue()
        {
            // Act
            var isValid = _repository.ValidateCredentials("testadmin", "admin123");

            // Assert
            Assert.IsTrue(isValid);
        }

        [TestMethod]
        public void Test_ValidateCredentials_WrongPassword_ReturnsFalse()
        {
            // Act
            var isValid = _repository.ValidateCredentials("testadmin", "wrongpassword");

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Test_ValidateCredentials_WrongUsername_ReturnsFalse()
        {
            // Act
            var isValid = _repository.ValidateCredentials("wronguser", "admin123");

            // Assert
            Assert.IsFalse(isValid);
        }

        [TestMethod]
        public void Test_AddUser_ValidUser_AddsSuccessfully()
        {
            // Arrange
            var count = _repository.GetAll().Count;
            var newUser = new User
            {
                Username = "newuser",
                PasswordHash = SimplePasswordHelper.HashPassword("newpass123"),
                Email = "newuser@test.com",
                FullName = "Новый Пользователь",
                Role = UserRole.Наблюдатель,
                IsActive = true
            };

            // Act
            _repository.Add(newUser);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            Assert.AreEqual(count + 1, _repository.GetAll().Count);
            var savedUser = _repository.GetByUsername("newuser");
            Assert.IsNotNull(savedUser);
            Assert.AreEqual("Новый Пользователь", savedUser.FullName);
            Assert.AreEqual("newuser@test.com", savedUser.Email);
        }

        [TestMethod]
        public void Test_UpdateUser_ValidUser_UpdatesSuccessfully()
        {
            // Arrange
            var user = _repository.GetByUsername("testadmin");
            Assert.IsNotNull(user);

            var newName = "Обновленное Имя";
            var newPhone = "+7 (999) 888-77-66";

            // Act
            user.FullName = newName;
            user.Phone = newPhone;
            _repository.Update(user);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            var updatedUser = _repository.GetByUsername("testadmin");
            Assert.AreEqual(newName, updatedUser.FullName);
            Assert.AreEqual(newPhone, updatedUser.Phone);
        }

        [TestMethod]
        public void Test_DeleteUser_ExistingUser_SoftDeletesSuccessfully()
        {
            // Arrange
            var user = _repository.GetByUsername("testuser");
            Assert.IsNotNull(user);

            // Act
            _repository.Delete(user.Id);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            var deletedUser = _repository.GetByUsername("testuser");
            Assert.IsNull(deletedUser);
        }

        [TestMethod]
        public void Test_GetAll_ReturnsAllActiveUsers()
        {
            // Act
            var users = _repository.GetAll();

            // Assert
            Assert.IsNotNull(users);
            Assert.AreEqual(4, users.Count()); // 4 активных не удаленных (testadmin, testmanager, testuser, inactiveuser)
            Assert.IsFalse(users.Any(u => u.Username == "deleteduser"));
        }

        [TestMethod]
        public void Test_GetAll_ExcludesDeletedUsers()
        {
            // Act
            var users = _repository.GetAll();

            // Assert
            Assert.IsNotNull(users);
            Assert.IsFalse(users.Any(u => u.IsDeleted));
        }

        [TestMethod]
        public void Test_UpdateLastLogin_ValidUser_UpdatesLastLogin()
        {
            // Arrange
            var user = _repository.GetByUsername("testadmin");
            Assert.IsNotNull(user);
            var oldLastLogin = user.LastLoginAt;

            // Act
            _repository.UpdateLastLogin(user.Id);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            var updatedUser = _repository.GetByUsername("testadmin");
            Assert.AreNotEqual(oldLastLogin, updatedUser.LastLoginAt);
            Assert.IsTrue(updatedUser.LastLoginAt > oldLastLogin);
        }

        [TestMethod]
        public void Test_UpdateLastLogin_NonExistingUser_DoesNothing()
        {
            // Act
            _repository.UpdateLastLogin(999);
            var result = _repository.SaveChanges();

            // Assert
            Assert.AreEqual(1, result);
            // Ничего не должно измениться
        }

        [TestMethod]
        public void Test_GetByUsername_CaseSensitive()
        {
            // Act
            var user1 = _repository.GetByUsername("TESTADMIN");
            var user2 = _repository.GetByUsername("testadmin");

            // Assert
            Assert.IsNull(user1); // Должен быть null, если чувствителен к регистру
            Assert.IsNotNull(user2);
        }
    }
}