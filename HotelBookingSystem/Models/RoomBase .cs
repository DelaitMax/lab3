namespace HotelsManager
{
    public abstract class RoomBase : IRoom
    {
        public string RoomNumber { get; protected set; }
        public abstract RoomType Type { get; }
        public abstract decimal BasePrice { get; }
        public abstract int Capacity { get; }
        public bool IsAvailable { get; set; } = true;

        public abstract string GetDescription();

        public virtual decimal CalculateTotalPrice(int days)
        {
            if (days <= 0)
                throw new ArgumentOutOfRangeException(nameof(days), "Количество ночей должно быть больше 0");

            return BasePrice * days;
        }
    }
}
