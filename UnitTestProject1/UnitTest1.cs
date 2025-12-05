using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;

namespace MozaikaApp.Tests
{
    [TestClass]
    public class LoginTests
    {
        // ========== ПОЗИТИВНЫЕ ТЕСТ-КЕЙСЫ ==========

        [TestMethod]
        public void Login_ValidCredentials_ReturnsTrue()
        {
            // Arrange
            string username = "admin";
            string password = "admin123";
            bool expected = true;

            // Act
            bool actual = ValidateLogin(username, password);

            // Assert
            Assert.AreEqual(expected, actual, "Валидные учетные данные должны проходить проверку");
        }

        [TestMethod]
        public void Material_Validation_ValidDataPasses()
        {
            // Arrange
            string name = "Valid Material";
            decimal price = 50.0m;
            decimal minQuantity = 10.0m;

            // Act
            bool isValid = ValidateMaterialData(name, price, minQuantity);

            // Assert
            Assert.IsTrue(isValid, "Корректные данные материала должны проходить валидацию");
        }

        [TestMethod]
        public void Supplier_CalculateRating_ValidRange()
        {
            // Arrange
            decimal rating = 4.5m;

            // Act
            bool isValid = ValidateSupplierRating(rating);

            // Assert
            Assert.IsTrue(isValid, "Рейтинг 4.5 должен быть в допустимом диапазоне (0-10)");
        }

        // ========== НЕГАТИВНЫЕ ТЕСТ-КЕЙСЫ ==========

        [TestMethod]
        public void Login_InvalidPassword_ReturnsFalse()
        {
            // Arrange
            string username = "admin";
            string password = "wrongpassword";
            bool expected = false;

            // Act
            bool actual = ValidateLogin(username, password);

            // Assert
            Assert.AreEqual(expected, actual, "Неверный пароль должен приводить к ошибке");
        }

        [TestMethod]
        public void Material_AddWithNegativePrice_FailsValidation()
        {
            // Arrange
            string materialName = "Test Material";
            decimal price = -50.0m;
            decimal minQuantity = 10.0m;

            // Act
            bool isValid = ValidateMaterialData(materialName, price, minQuantity);

            // Assert
            Assert.IsFalse(isValid, "Материал с отрицательной ценой не должен проходить валидацию");
        }

        [TestMethod]
        public void Supplier_RatingOutOfRange_FailsValidation()
        {
            // Arrange
            decimal rating = 15.0m;

            // Act
            bool isValid = ValidateSupplierRating(rating);

            // Assert
            Assert.IsFalse(isValid, "Рейтинг вне допустимого диапазона (0-10) не должен проходить валидацию");
        }

        // ========== ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ==========

        private bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                return false;

            var validUsers = new[]
            {
                new { Username = "admin", Password = "admin123", Role = "Админ" },
                new { Username = "manager", Password = "manager123", Role = "Менеджер" },
                new { Username = "technologist", Password = "tech123", Role = "Технолог" }
            };

            foreach (var user in validUsers)
            {
                if (user.Username == username && user.Password == password)
                    return true;
            }

            return false;
        }

        private bool ValidateSupplierRating(decimal rating)
        {
            return rating >= 0 && rating <= 10;
        }

        private bool ValidateMaterialData(string name, decimal price, decimal minQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            if (price < 0)
                return false;

            if (minQuantity < 0)
                return false;

            return true;
        }
    }
}