
using Moq;
using WebAPIDemo.Services;

namespace WebAPIDemo.Tests
{
    internal class PrijsTests
    {
        [TestCase(100, 0.21, 121)]
        [TestCase(200, 0.21, 242)]
        [TestCase(100, 0.06, 106)]
        [TestCase(90.25, 0.06, 95.66)]
        public void BerekenTotaalPrijs_PrijsOnder1000Euro_GeenKorting(decimal prijs, decimal btw, decimal verwachtTotaal) {
            // Arrange
            Mock <PrijsRepo> prijsRepo = new Mock <PrijsRepo>();
            prijsRepo.Setup(x => x.GetPrijsVoorProduct(It.IsAny<int>())).Returns(prijs);

            PrijsService _service = new PrijsService(prijsRepo.Object);

            // Act
            decimal totaal = _service.BerekenTotaalPrijs(1, btw);

            // Assert
            Assert.AreEqual(verwachtTotaal, totaal);
        }

        [TestCase(2000, 0.06, 1908)]
        [TestCase(2000, 0.21, 2178)]
        [TestCase(5000.12, 0.21, 5445.13)]
        public void BerekenTotaalPrijs_PrijsBoven1000Euro_10ProcentKorting(decimal prijs, decimal btw, decimal verwachtTotaal)
        {
            // Arrange
            Mock<PrijsRepo> prijsRepo = new Mock<PrijsRepo>();
            prijsRepo.Setup(x => x.GetPrijsVoorProduct(It.IsAny<int>())).Returns(prijs);

            PrijsService _service = new PrijsService(prijsRepo.Object);

            // Act
            decimal totaal = _service.BerekenTotaalPrijs(1, btw);

            // Assert
            Assert.AreEqual(verwachtTotaal, totaal);
        }

        //[Test]
        //public void BerekenTotaalPrijs_PrijsKleinerDan0_GeeftError()
        //{
        //    // Arrange
        //    decimal prijs = -100;
        //    decimal btw = 0.21m;
        //    PrijsService _service = new PrijsService();

        //    // Act
        //    var exception = Assert.Throws<ArgumentException>(() => _service.BerekenTotaalPrijs(prijs, btw));

        //    //Assert
        //    Assert.That(exception.Message, Is.EqualTo("Bedrag kan niet kleiner zijn dan 0."));
        //}

        //[Test]
        //[Ignore("Test is nog niet klaar.")]
        //public void VolledigeApplicatieWerktHeelGoed()
        //{
        //    //Assert.Fail();
        //    throw new NotImplementedException();
        //}
    }
}
