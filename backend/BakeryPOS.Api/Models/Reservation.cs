using System;

namespace BakeryPOS.Api.Models
{
    public enum ReservationStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class Reservation
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = string.Empty; // ชื่อลูกค้า
        public string Phone { get; set; } = string.Empty; // เบอร์โทรศัพท์
        public int ProductId { get; set; } // รหัสสินค้า
        public int Quantity { get; set; } // จำนวนที่จอง
        public DateTime PickupDate { get; set; } // วันที่รับสินค้า
        public ReservationStatus Status { get; set; } = ReservationStatus.Pending; // สถานะการจอง
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // วันที่สร้างข้อมูล
    }
}
