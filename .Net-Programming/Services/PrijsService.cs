
namespace WebAPIDemo.Services
{
    public class PrijsService
    {
        private readonly PrijsRepo _prijsRepo;

        public PrijsService(PrijsRepo prijsRepo)
        {
                _prijsRepo = prijsRepo;
        }

        public decimal BerekenTotaalPrijs(int id, decimal btw)
        {
            decimal prijs = _prijsRepo.GetPrijsVoorProduct(id);

            // Defensive
            if(prijs < 0)
            {
                throw new ArgumentException("Bedrag kan niet kleiner zijn dan 0.");
            }

            decimal prijsMetBtw = prijs + prijs * btw; 
            
            if(prijs > 1000)
            {
                return Math.Round(prijsMetBtw * 0.9m, 2);
            }

            return Math.Round(prijsMetBtw, 2);
        }
    }
}
