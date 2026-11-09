namespace HotelsManager
{
    public class RegularPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше 0");

            return basePrice * days;
        }
    }
}
