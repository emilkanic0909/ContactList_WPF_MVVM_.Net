using Moq;
using Softing_AdressBuch_Khusainov.Models;
using Softing_AdressBuch_Khusainov.Services;
using Softing_AdressBuch_Khusainov.Services.Facade;
using Softing_AdressBuch_Khusainov.Services.Interfaces;
using Softing_AdressBuch_Khusainov.Services.Storages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Softing_AdressBuch_Khusainov.Tests.Services.Facade
{
    internal class JSONFileHandlerFacadeTest
    {
        private string _tempFilePath = string.Empty;
        #region UnitTests

        [Test]
        public void LoadTest_Correct_Path_EmptyEnumerable()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "TestReturn.json";
            _fileDiagService.Setup(x => x.OpenFile()).Returns(returnJson);
            _storageService.Setup(x => x.Load(It.IsAny<string>())).Returns(Enumerable.Empty<Contact>);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Load();

            Assert.That(result, Is.Empty);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _storageService.Verify(x => x.Load(It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void LoadTest_Correct_Path_FilledEnumerable()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "TestReturn.json";
            _fileDiagService.Setup(x => x.OpenFile()).Returns(returnJson);
            _storageService.Setup(x => x.Load(It.IsAny<string>())).Returns(new [] {new Contact("ABC", "CDE"), new Contact()});

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Load();

            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.Any( x=> x.Name == "ABC" && x.FamilyName == "CDE" && x.Address==""), Is.True);
            Assert.That(result.Any(x => x.Name == "" && x.FamilyName == "" && x.Address == ""), Is.True);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _storageService.Verify(x => x.Load(It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void LoadTest_InCorrect_Path()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "Incorrect.exe";
            _fileDiagService.Setup(x => x.OpenFile()).Returns(returnJson);
            _storageService.Setup(x => x.Load(It.IsAny<string>())).Returns(Enumerable.Empty<Contact>());

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Load();

            Assert.That(result, Is.Empty); 
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _storageService.Verify(x => x.Load(It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void LoadTest_OpenFileFails()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "";
            _fileDiagService.Setup(x => x.OpenFile()).Returns(returnJson);
            _storageService.Setup(x => x.Load(It.IsAny<string>())).Returns(Enumerable.Empty<Contact>());

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Load();

            Assert.That(result, Is.Empty);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _storageService.Verify(x => x.Load(It.Is<string>(str => str == returnJson)), Times.Never);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void SaveTest_Correct_Path_EmptyCollection()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "TestReturn.json";
            _fileDiagService.Setup(x => x.SaveFile()).Returns(returnJson);
            _storageService.Setup(x => x.Save(It.IsAny<IEnumerable<Contact>>(), It.IsAny<string>())).Returns(true);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Save([]);

            Assert.That(result, Is.True);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _storageService.Verify(x => x.Save(It.Is<IEnumerable<Contact>>(x => x.Count() == 0), It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void SaveTest_Correct_Path_FilledCollection()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "TestReturn.json";
            _fileDiagService.Setup(x => x.SaveFile()).Returns(returnJson);
            _storageService.Setup(x => x.Save(It.IsAny<IEnumerable<Contact>>(), It.IsAny<string>())).Returns(true);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            Contact contact = new Contact("A","B");
            var result = facade.Save(new []{ contact});

            Assert.That(result, Is.True);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _storageService.Verify(x => x.Save(It.Is<IEnumerable<Contact>>(x => x.Contains(contact)), It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }



        [Test]
        public void SaveTest_InCorrect_Path()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "Incorrect.exe";
            _fileDiagService.Setup(x => x.SaveFile()).Returns(returnJson);
            _storageService.Setup(x => x.Save(It.IsAny<IEnumerable<Contact>>(), It.IsAny<string>())).Returns(false);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Save([]);

            Assert.That(result, Is.False);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _storageService.Verify(x => x.Save(It.Is<IEnumerable<Contact>>(x => x.Count() == 0), It.Is<string>(str => str == returnJson)), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        [Test]
        public void SaveTest_OpenFileFails()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            Mock<IDataStorageService<Contact>> _storageService = new Mock<IDataStorageService<Contact>>();

            string returnJson = "";
            _fileDiagService.Setup(x => x.OpenFile()).Returns(returnJson);
            _storageService.Setup(x => x.Load(It.IsAny<string>())).Returns(Enumerable.Empty<Contact>());

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService.Object);

            var result = facade.Save([]);

            Assert.That(result, Is.False);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            _storageService.VerifyNoOtherCalls();
        }

        #endregion

        #region Integration Tests
        [Test]
        public void IntegrationLoadTest_Correct_Path_EmptyEnumerable()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            IDataStorageService<Contact> _storageService = new JSONFileStorageService<Contact>();

            _tempFilePath = Path.GetTempFileName();
            File.WriteAllText(_tempFilePath, JsonSerializer.Serialize(new List<Contact>()));

            _fileDiagService.Setup(x => x.OpenFile()).Returns(_tempFilePath);
            
            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService);

            var result = facade.Load();

            Assert.That(result, Is.Empty);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
        }

        [Test]
        public void IntegrationLoadTest_Correct_Path_SomeContacts()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            IDataStorageService<Contact> _storageService = new JSONFileStorageService<Contact>();

            _tempFilePath = Path.GetTempFileName();
            File.WriteAllText(_tempFilePath, JsonSerializer.Serialize(new List<Contact>() { new Contact("ABC", "CDE"), new Contact() }));

            _fileDiagService.Setup(x => x.OpenFile()).Returns(_tempFilePath);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService);

            var result = facade.Load();

            Assert.That(result.Count(), Is.EqualTo(2));
            Assert.That(result.Any(x => x.Name == "ABC" && x.FamilyName == "CDE" && x.Address == ""), Is.True);
            Assert.That(result.Any(x => x.Name == "" && x.FamilyName == "" && x.Address == ""), Is.True);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
        }


        [Test]
        public void IntegrationLoadTest_Correct_Path_WrongData()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            IDataStorageService<Contact> _storageService = new JSONFileStorageService<Contact>();

            _tempFilePath = Path.GetTempFileName();
            File.WriteAllText(_tempFilePath, JsonSerializer.Serialize(new List<string>() { "edcvd","asdasd","sdas" }));

            _fileDiagService.Setup(x => x.OpenFile()).Returns(_tempFilePath);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService);

            var result = facade.Load();

            Assert.That(result, Is.Empty);
            _fileDiagService.Verify(x => x.OpenFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
        }

        [Test]
        public void IntegarationSaveTest_Correct_Path_EmptyCollection()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            IDataStorageService<Contact> _storageService = new JSONFileStorageService<Contact>();

            _tempFilePath = Path.GetTempFileName();
            _fileDiagService.Setup(x => x.SaveFile()).Returns(_tempFilePath);
            
            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService);

            var result = facade.Save([]);

            Assert.That(result, Is.True);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();
            Assert.That(JsonSerializer.Deserialize<IEnumerable<Contact>>(File.ReadAllText(_tempFilePath)), Is.Empty);
        }

        [Test]
        public void IntegarationSaveTest_Correct_Path_FilledCollection()
        {
            Mock<IFileDialogService> _fileDiagService = new Mock<IFileDialogService>();
            IDataStorageService<Contact> _storageService = new JSONFileStorageService<Contact>();

            _tempFilePath = Path.GetTempFileName();
            _fileDiagService.Setup(x => x.SaveFile()).Returns(_tempFilePath);

            var facade = new JSONFileHandlerFacade<Contact>(_fileDiagService.Object, _storageService);

            Contact contact = new Contact("A", "B") {Address="C" };
            Contact contact2 = new Contact("A2", "B2");
            var result = facade.Save(new[] { contact, contact2 });

            Assert.That(result, Is.True);
            _fileDiagService.Verify(x => x.SaveFile(), Times.Once);
            _fileDiagService.VerifyNoOtherCalls();

            IEnumerable<Contact> resultFromJson = JsonSerializer.Deserialize<IEnumerable<Contact>>(File.ReadAllText(_tempFilePath)) ?? Enumerable.Empty<Contact>();
            Assert.That(resultFromJson.Count(), Is.EqualTo(2));
            Assert.That(resultFromJson.Any(x => x.Name == "A" && x.FamilyName == "B" && x.Address == "C"), Is.True);
            Assert.That(resultFromJson.Any(x => x.Name == "A2" && x.FamilyName == "B2" && x.Address == ""), Is.True);

        }

        #endregion

        [TearDown]
        public void Cleanup()
        {
            if (File.Exists(_tempFilePath))
                File.Delete(_tempFilePath);
        }
    }
}
