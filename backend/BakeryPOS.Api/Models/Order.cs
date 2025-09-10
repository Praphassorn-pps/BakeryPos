using System;
using System.Collections.Generic;

namespace BakeryPOS.Api.Models
{
    public enum OrderStatus
    {
        Pending,
        Completed,
        Cancelled
    }

    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; } = string.Empty; // หมายเลขคำสั่งซื้อ
        public int CustomerId { get; set; } // รหัสลูกค้า
        public decimal TotalPrice { get; set; } // ราคารวม (คำนวณจาก OrderItems)
        public OrderStatus Status { get; set; } = OrderStatus.Pending; // สถานะคำสั่งซื้อ
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // วันที่สร้าง
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>(); // รายการสินค้าในคำสั่งซื้อ
    }
}
