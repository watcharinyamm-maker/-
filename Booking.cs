using System;

namespace โปรแกรมบันทึกการจองห้องประชุม
{
    public class Booking
    {
        public string BookingID { get; set; }
        public string RoomName { get; set; }
        public string BookerName { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Purpose { get; set; }
    }
}
