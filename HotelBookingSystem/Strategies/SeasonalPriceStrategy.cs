namespace HotelsManager
{
    public class SeasonalPriceStrategy : IPriceStrategy
    {
        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше 0");

            decimal total = 0m;
            for (int i = 0; i < days; i++)
            {
                total += basePrice * GetSeasonMultiplier(checkInDate.Date.AddDays(i));
            }
            return total;
        }

        private static decimal GetSeasonMultiplier(DateTime date)
        {
            bool newYear = (date.Month == 12 && date.Day >= 20) || (date.Month == 1 && date.Day <= 10);
            if (newYear) return 1.5m;
            if (date.Month >= 6 && date.Month <= 8) return 1.3m;
            return 1.0m;
        }
    }
}
