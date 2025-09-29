using Miniprojekt_Sparz.Core.ViewModels;
using Miniprojekt_Sparz.Data;
using Miniprojekt_Sparz.Data.Services;
using Miniprojekt_Sparz.ViewModels;
using Moq;

namespace TestProject1
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }

        [Test]
        public void LoadData_ShouldFillEntries()
        {
            // Arrange
            var MockRepository = new Mock<IRepository>();
            MockRepository.Setup(r => r.GetAll()).Returns(new List<Miniprojekt_Sparz.Data.Entry>
            {
                new Miniprojekt_Sparz.Data.Entry { Name = "Test Entry 1", Zielbetrag = 100, Beschreibung = "Beschreibung 1", Deadline = DateTime.Now.AddDays(10) },
                new Miniprojekt_Sparz.Data.Entry { Name = "Test Entry 2", Zielbetrag = 200, Beschreibung = "Beschreibung 2", Deadline = DateTime.Now.AddDays(20) }
            });

            MainViewModel viewModel = new MainViewModel(MockRepository.Object);

            // Act
            viewModel.LoadDataCommand.Execute(null);

            // Assert
            Assert.That(viewModel.Entries, Is.Not.Empty);
            Assert.That(viewModel.Entries.Count, Is.EqualTo(2));
        }
    }
}
