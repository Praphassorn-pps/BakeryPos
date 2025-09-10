using System;

namespace BakeryPOS.Api.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; } // รหัสคำสั่งซื้อ
        public int ProductId { get; set; } // รหัสสินค้า
        public int Quantity { get; set; } // จำนวน
        public decimal Price { get; set; } // ราคาต่อหน่วย
    }
}
