namespace HotelsManager
{
    public class LongStayDiscountStrategy : IPriceStrategy
    {
        private readonly IPriceStrategy _inner;

        public LongStayDiscountStrategy(IPriceStrategy inner)
        {
            _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        }

        public decimal CalculatePrice(decimal basePrice, int days, DateTime checkInDate)
        {
            decimal price = _inner.CalculatePrice(basePrice, days, checkInDate);
            return price * (1m - GetDiscount(days));
        }

        private static decimal GetDiscount(int days)
        {
            if (days >= 7) return 0.15m;
            if (days >= 3) return 0.05m;
            return 0m;
        }
    }
}
