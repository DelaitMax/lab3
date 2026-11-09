namespace HotelsManager
{
    public class StandardRoom : RoomBase
    {
        public StandardRoom(string roomNumber)
        {
            RoomNumber = roomNumber;
        }

        public override RoomType Type => RoomType.Standard;

        public override decimal BasePrice
        {
            get
            {
                return 2500m;
            }
        }

        public override int Capacity
        {
            get
            {
                return 2;
            }
        }

        public override string GetDescription()
        {
            return $"Стандартный номер {RoomNumber} (до {Capacity} гостей)";
        }
    }
}
