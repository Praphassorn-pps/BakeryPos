using System;

namespace BakeryPOS.Api.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty; // ชื่อสินค้า
        public string Description { get; set; } = string.Empty; // รายละเอียดสินค้า
        public decimal Price { get; set; } // ราคาสินค้า (ต้องมากกว่า 0)
        public string Category { get; set; } = string.Empty; // หมวดหมู่สินค้า
        public string ImageUrl { get; set; } = string.Empty; // URL รูปภาพสินค้า
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; // วันที่สร้างข้อมูล
    }
}
