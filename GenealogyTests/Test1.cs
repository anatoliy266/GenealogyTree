using GenealogyTree.Controllers;
using GenealogyTree.DB.Models;
using GenealogyTree.DBContext;
using GenealogyTree.DTO;
using GenealogyTree.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GenealogyTree.Tests
{
    [TestClass]
    public class GenealogyDBRepositoryServiceTests
    {
        private GenealogyDBContext _context;
        private GenealogyDBRepositoryService _service;

        [TestInitialize]
        public void Initialize()
        {
            var connectionString = "Server=(localdb)\\mssqllocaldb;Database=GenealogyTreeDBTest;Trusted_Connection=True;MultipleActiveResultSets=true";

            // 2. Build the options manually (This tells EF to use SQL Server)
            var options = new DbContextOptionsBuilder<GenealogyDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            // 3. Pass those options to the constructor
            _context = new GenealogyDBContext(options);

            // 4. Prepare the database
            _context.Database.EnsureDeleted(); // Clear old test data
            _context.Database.EnsureCreated(); // Create fresh tables

            _service = new GenealogyDBRepositoryService(_context);
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            var persons = new List<PersonData>
            {
                new PersonData { Name = "John", Age = 30, Sex = DB.Models.Sex.Male, FatherId = null, MotherId = null },
                new PersonData { Name = "Jane", Age = 28, Sex = DB.Models.Sex.Female, FatherId = null, MotherId = null },
                new PersonData { Name = "Bob", Age = 10, Sex = DB.Models.Sex.Male, FatherId = 1, MotherId = 2 }
            };

            _context.PersonData.AddRange(persons);
            _context.SaveChanges();
        }

        [TestMethod]
        public void CreatePersonData_ShouldAddPersonAndReturnId()
        {
            // Arrange
            var newPersonDto = new PersonDTO
            {
                Name = "Alice",
                Age = 5,
                Sex = DTO.Sex.Female,
                Father = 1,
                Mother = 2
            };

            // Act
            var id = _service.CreatePersonData(newPersonDto);

            // Assert
            Assert.IsTrue(id > 0);
            var addedPerson = _context.PersonData.Find(id);
            Assert.IsNotNull(addedPerson);
            Assert.AreEqual("Alice", addedPerson.Name);
            Assert.AreEqual(1, addedPerson.FatherId);
            Assert.AreEqual(2, addedPerson.MotherId);
        }

        [TestMethod]
        public void DeletePersonData_ExistingId_ShouldReturnTrue()
        {
            // Act
            var result = _service.DeletePersonData(1);

            // Assert
            Assert.IsTrue(result);
            Assert.IsNull(_context.PersonData.Find(1));
        }

        [TestMethod]
        public void DeletePersonData_NonExistingId_ShouldReturnFalse()
        {
            // Act
            var result = _service.DeletePersonData(999);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void ReadAllPersonData_ShouldReturnAllPersons()
        {
            // Act
            var persons = _service.ReadAllPersonData();

            // Assert
            Assert.AreEqual(3, persons.Count);
            Assert.AreEqual("John", persons[0].Name);
        }

        [TestMethod]
        public void UpdatePersonData_ValidUpdateWithoutCycle_ShouldReturnId()
        {
            // Arrange
            var updateDto = new PersonDTO
            {
                Name = "John Updated",
                Age = 31,
                Sex = DTO.Sex.Male,
                Father = null,
                Mother = null
            };

            // Act
            var result = _service.UpdatePersonData(updateDto, 1);

            // Assert
            Assert.AreEqual(1, result);
            var updated = _context.PersonData.Find(1);
            Assert.AreEqual("John Updated", updated.Name);
            Assert.AreEqual(31, updated.Age);
        }

        [TestMethod]
        public void UpdatePersonData_WithCycleInFather_ShouldNotUpdateFather()
        {
            // Arrange
            // Пытаемся сделать отца (Id=1) сыном (Id=3) -> цикл
            var updateDto = new PersonDTO
            {
                Father = 3  // попытка сделать отца ребенком
            };

            // Act
            var result = _service.UpdatePersonData(updateDto, 1);

            // Assert
            Assert.AreEqual(-1, result); // обновление всё равно возвращает id, но FatherId не изменился
            var person = _context.PersonData.Find(1);
            Assert.IsNull(person.FatherId); // осталось как было (null)
        }

        [TestMethod]
        public void UpdatePersonData_WithCycleInMother_ShouldNotUpdateMother()
        {
            // Arrange
            // Пытаемся сделать мать (Id=2) дочерью (Id=3) -> цикл
            var updateDto = new PersonDTO
            {
                Mother = 3
            };

            // Act
            var result = _service.UpdatePersonData(updateDto, 2);

            // Assert
            Assert.AreEqual(-1, result);
            var person = _context.PersonData.Find(2);
            Assert.IsNull(person.MotherId);
        }

        [TestMethod]
        public void UpdatePersonData_NonExistingId_ShouldReturnMinusOne()
        {
            // Arrange
            var updateDto = new PersonDTO { Name = "Ghost" };

            // Act
            var result = _service.UpdatePersonData(updateDto, 999);

            // Assert
            Assert.AreEqual(-1, result);
        }
    }

    [TestClass]
    public class GenealogyControllerTests
    {
        private GenealogyDBContext _context;
        private GenealogyDBRepositoryService _service;
        private GenealogyController _controller;

        [TestInitialize]
        public void Initialize()
        {
            // InMemory база данных
            var connectionString = "Server=(localdb)\\mssqllocaldb;Database=GenealogyTreeDBTest;Trusted_Connection=True;MultipleActiveResultSets=true";

            // 2. Build the options manually (This tells EF to use SQL Server)
            var options = new DbContextOptionsBuilder<GenealogyDBContext>()
                .UseSqlServer(connectionString)
                .Options;

            // 3. Pass those options to the constructor
            _context = new GenealogyDBContext(options);

            // 4. Prepare the database
            _context.Database.EnsureDeleted(); // Clear old test data
            _context.Database.EnsureCreated(); // Create fresh tables

            _service = new GenealogyDBRepositoryService(_context);

            // ВОТ ЭТОГО НЕ ХВАТАЛО:
            _controller = new GenealogyController(_service);

            // Начальные данные
            _context.PersonData.AddRange(
                new PersonData { Name = "John", Age = 30, Sex = DB.Models.Sex.Male },
                new PersonData { Name = "Jane", Age = 28, Sex = DB.Models.Sex.Female }
            );
            _context.SaveChanges();
            var j = 0;
        }

        [TestMethod]
        public void AddPerson_ShouldReturnNewId()
        {
            // Arrange
            var newPerson = new PersonDTO
            {
                Name = "Alice",
                Age = 5,
                Sex = DTO.Sex.Female
            };

            // Act
            var result = _controller.AddPerson(newPerson);

            // Assert
            Assert.IsTrue(result > 0);
            var added = _context.PersonData.Find(result);
            Assert.AreEqual("Alice", added.Name);
        }

        [TestMethod]
        public void DeletePerson_ExistingId_ShouldRemovePerson()
        {
            // Act
            _controller.DeletePerson(1);

            // Assert
            Assert.IsNull(_context.PersonData.Find(1));
        }

        [TestMethod]
        public void DeletePerson_NonExistingId_ShouldNotThrow()
        {
            // Act & Assert (просто проверяем, что метод не выбрасывает исключение)
            try
            {
                _controller.DeletePerson(999);
            }
            catch (Exception)
            {
                Assert.Fail("DeletePerson should not throw on non-existing id");
            }
        }

        [TestMethod]
        public void GetAllPersons_ShouldReturnList()
        {
            // Act
            var result = _controller.GetAllPersons();

            // Assert
            Assert.AreEqual(2, result.Count);
            Assert.AreEqual("John", result[0].Name);
        }

        [TestMethod]
        public void UpdatePerson_ValidData_ShouldReturnId()
        {
            // Arrange
            var updateDto = new PersonDTO
            {
                Name = "John Updated",
                Age = 31
            };

            // Act
            var result = _controller.UpdatePerson(1, updateDto);

            // Assert
            Assert.AreEqual(1, result);
            var updated = _context.PersonData.Find(1);
            Assert.AreEqual("John Updated", updated.Name);
            Assert.AreEqual(31, updated.Age);
        }

        [TestMethod]
        public void UpdatePerson_NonExistingId_ShouldReturnMinusOne()
        {
            // Arrange
            var updateDto = new PersonDTO { Name = "Ghost" };

            // Act
            var result = _controller.UpdatePerson(999, updateDto);

            // Assert
            Assert.AreEqual(-1, result);
        }
    }
}