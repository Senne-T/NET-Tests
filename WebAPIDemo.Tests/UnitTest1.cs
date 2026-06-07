using WebAPIDemo.Services;

namespace WebAPIDemo.Tests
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
        public void ResultaatIsGelijkAanBedragPlusBtw()
        {
            // Test bestaat altijd uit de 3 A's
            // 1. Arrange -> Data verzamelen
            double bedrag = 100;
            double btw = 0.21;
            double verwachteResultaat = 121;

            // 2. Act -> Methode uitvoeren
            double resultaat = bedrag + (bedrag * btw);

            // 3. Assert -> Vergelijk resultaten
            //Assert.AreEqual(verwachteResultaat, resultaat);
            Assert.That(resultaat, Is.EqualTo(verwachteResultaat));
        }

        [Test]
        public void ResultaatIsGelijkAanBedragPlusBtwInAndereApp()
        {
            // Test bestaat altijd uit de 3 A's
            // 1. Arrange -> Data verzamelen
            double bedrag = 100;
            double btw = 0.21;
            double verwachteResultaat = 121;

            BtwService btwService = new BtwService();
            btwService.bedrag = bedrag;
            btwService.btw = btw;

            // 2. Act (test altijd in andere klasse) -> Methode 
            btwService.BerekenBtw();

            // 3. Assert -> Vergelijk resultaten
            //Assert.AreEqual(verwachteResultaat, resultaat);
            Assert.That(btwService.resultaat, Is.EqualTo(verwachteResultaat));
        }
        
        [Test]
        public void ResultaatIsGelijkAanBedragPlusBtwInAndereAppCorrect()
        {
            // Test bestaat altijd uit de 3 A's
            // 1. Arrange -> Data verzamelen
            double bedrag = 100;
            double btw = 0.21;
            double verwachteResultaat = 121;

            BtwService btwService = new BtwService();

            // 2. Act (test altijd in andere klasse) -> Methode 
            double resultaat = btwService.BerekenBtw(bedrag, btw);

            // 3. Assert -> Vergelijk resultaten
            //Assert.AreEqual(verwachteResultaat, resultaat);
            Assert.That(resultaat, Is.EqualTo(verwachteResultaat));
        }

        
    }
}