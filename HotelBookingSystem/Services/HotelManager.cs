namespace HotelsManager
{
    public class HotelManager
    {
        private List<IRoom> _rooms = new List<IRoom>();
        private List<Booking> _bookings = new List<Booking>();       
        private NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public void AddRoom(IRoom room)
        {
            _rooms.Add(room);
        }

        public List<IRoom> FindAvailableRooms()
        {
            return _rooms.Where(room => room.IsAvailable).ToList();
        }

        public List<IRoom> FindAvailableRooms(RoomType roomType)
        {
            return _rooms.Where(room => room.IsAvailable && room.Type == roomType).ToList();
        }

        public List<IRoom> SearchRooms(RoomType? type = null, int? minCapacity = null, decimal? maxPricePerNight = null)
        {
            return _rooms
                .Where(r => r.IsAvailable)
                .Where(r => type == null || r.Type == type)
                .Where(r => minCapacity == null || r.Capacity >= minCapacity)
                .Where(r => maxPricePerNight == null || r.BasePrice <= maxPricePerNight)
                .OrderBy(r => r.BasePrice)
                .ToList();
        }

        public Booking CreateBooking(string roomNumber, string guestName, string guestEmail,
                                   DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            var room = _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room == null)
                throw new InvalidOperationException($"Номер {roomNumber} не найден");
            if (!room.IsAvailable)
                throw new InvalidOperationException($"Номер {roomNumber} уже занят");

            var booking = new Booking(room, guestName, checkIn, checkOut, priceStrategy, guestEmail);

            foreach (var notification in _notificationManager.Notifications)
                booking.Attach(notification);

            room.IsAvailable = false;
            _bookings.Add(booking);

            _notificationManager.Broadcast(
                $"Бронирование #{booking.BookingId} создано: {room.GetDescription()}, " +
                $"{booking.Nights} ноч., стоимость {booking.TotalPrice} руб.",
                guestEmail);

            return booking;
        }

        public void ShowHotelStatus()
        {
            int total = _rooms.Count;
            int free = _rooms.Count(r => r.IsAvailable);

            Console.WriteLine("Состояние отеля");
            Console.WriteLine($"Всего номеров: {total}, свободно: {free}, занято: {total - free}");

            var active = _bookings.Where(b => b.Status != BookingStatus.Cancelled).ToList();
            Console.WriteLine($"Активных бронирований: {active.Count}");
            foreach (var b in active)
            {
                Console.WriteLine($"  #{b.BookingId} | {b.GuestName} | номер {b.Room.RoomNumber} | " +
                                  $"{b.CheckIn:dd.MM.yyyy}-{b.CheckOut:dd.MM.yyyy} | {b.TotalPrice} руб. | {b.Status}");
            }
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
        {
            var result = new Dictionary<RoomType, int>();
            foreach (RoomType type in Enum.GetValues(typeof(RoomType)))
                result[type] = _rooms.Count(r => r.Type == type);
            return result;
        }
    }
}
