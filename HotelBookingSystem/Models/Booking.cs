namespace HotelsManager
{
    public class Booking
    {
        private static int _nextId = 1;     

        private List<INotification> _notifications = new List<INotification>();

        public int BookingId { get; }
        public IRoom Room { get; }
        public string GuestName { get; }
        public string GuestEmail { get; }
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public int Nights { get; }
        public decimal TotalPrice { get; }
        public BookingStatus Status { get; private set; } = BookingStatus.Pending;

        public Booking(IRoom room, string guestName, DateTime checkIn, DateTime checkOut,
                       IPriceStrategy priceStrategy, string guestEmail = "")
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            if (priceStrategy == null) throw new ArgumentNullException(nameof(priceStrategy));
            if (string.IsNullOrWhiteSpace(guestName))
                throw new ArgumentException("Имя гостя не может быть пустым", nameof(guestName));
            if (checkOut.Date <= checkIn.Date)
                throw new ArgumentException("Дата выезда должна быть позже даты заезда");

            Room = room;
            GuestName = guestName;
            GuestEmail = guestEmail;
            CheckIn = checkIn;
            CheckOut = checkOut;
            Nights = (checkOut.Date - checkIn.Date).Days;
            BookingId = _nextId++;

            TotalPrice = priceStrategy.CalculatePrice(room.BasePrice, Nights, checkIn);
        }

        public void Attach(INotification notification)
        {
            if (!_notifications.Contains(notification))
                _notifications.Add(notification);
        }

        public void Detach(INotification notification)
        {
            _notifications.Remove(notification);
        }

        public void Confirm()
        {
            if (Status != BookingStatus.Pending)
                throw new InvalidOperationException($"Нельзя подтвердить бронь в статусе {Status}");

            Status = BookingStatus.Confirmed;
            Notify($"Бронирование #{BookingId} подтверждено: {Room.GetDescription()}, " +
                   $"{CheckIn:dd.MM.yyyy}-{CheckOut:dd.MM.yyyy}, к оплате {TotalPrice} руб.");
        }

        public void Cancel()
        {
            if (Status == BookingStatus.Cancelled)
                throw new InvalidOperationException("Бронь уже отменена");

            Status = BookingStatus.Cancelled;
            Room.IsAvailable = true;      
            Notify($"Бронирование #{BookingId} отменено. Номер {Room.RoomNumber} освобождён.");
        }

        private void Notify(string message)
        {
            foreach (var notification in _notifications)
            {
                notification.Send(message, GuestEmail);
            }
        }
    }
}
