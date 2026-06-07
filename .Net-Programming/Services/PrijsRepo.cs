namespace WebAPIDemo.Services
{
    public class PrijsRepo
    {
        public virtual decimal GetPrijsVoorProduct(int id)
        {
            return new Random().Next(200, 2000);
        }
    }
}
