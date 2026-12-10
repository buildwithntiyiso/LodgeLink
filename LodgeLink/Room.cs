namespace LodgeLink
{
    public class Room
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Status { get; set; }

        public Room()
        {
            Status = "Available";
        }
    }
}