namespace HotelsManager
{
    public class WeekendPriceStrategy : IPriceStrategy
    {
        private const decimal WeekendMultiplier = 1.2m;

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            if (days <= 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше 0");

            decimal total = 0m;
            for (int i = 0; i < days; i++)
            {
                var night = checkInDate.Date.AddDays(i);
                bool isWeekend = night.DayOfWeek == DayOfWeek.Saturday || night.DayOfWeek == DayOfWeek.Sunday;
                total += isWeekend ? basePrice * WeekendMultiplier : basePrice;
            }
            return total;
        }
    }
}
