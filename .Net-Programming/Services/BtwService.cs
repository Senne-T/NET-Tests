
namespace WebAPIDemo.Services
{
    public class BtwService
    {
        public double bedrag;
        public double btw;
        public double resultaat;

        public void BerekenBtw()
        {
            resultaat = bedrag + (bedrag * btw);
        }

        public double BerekenBtw(double bedrag, double btw)
        {
            return bedrag + (bedrag * btw);
        }
    }
}
