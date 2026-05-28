using Application.DTOs;
using Infrastructure.Data;
using Core.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace YourProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
        public class InvoicesController(AppDbContext context) : ControllerBase
    {
        /// <summary> Lấy danh sách toàn bộ hóa đơn </summary>
        [HttpGet]
                public IActionResult GetAll() => Ok(context.Invoices.Include(i => i.Items).ToList());

        /// <summary> Tạo hóa đơn thanh toán mới </summary>
        [HttpPost]
                public async Task<IActionResult> Create([FromBody] CreateInvoiceDto request)
        {
            if (request == null || request.Items.Count == 0)
                return BadRequest("Thông tin hóa đơn không được để trống.");

            var invoice = new Invoice
            {
                PetId = request.PetId,
                CreatedAt = DateTime.Now,
                TotalAmount = request.Items.Sum(i => i.Quantity * i.Price),
                Status = "Pending", // Khớp với giá trị mặc định của bạn
                
                // SỬA LỖI: Dùng .Items (khớp với Invoice.cs) và UnitPrice (khớp với InvoiceItem.cs)
                Items = request.Items.Select(i => new InvoiceItem
                {
                    MedicineId = i.MedicineId,
                    Quantity = i.Quantity,
                    UnitPrice = i.Price // Map từ Price của DTO sang UnitPrice của Entity
                }).ToList()
            };

            context.Invoices.Add(invoice);
            await context.SaveChangesAsync();

            return Ok(new { Message = "Xuất hóa đơn thành công!", InvoiceId = invoice.Id });
        }

        /// <summary> Xem thông tin chi tiết một hóa đơn </summary>
        [HttpGet("{id}")]
                public IActionResult GetById(int id)
        {
            var invoice = context.Invoices
                .Include(i => i.Items)
                .FirstOrDefault(i => i.Id == id);

            if (invoice == null) return NotFound("Không tìm thấy hóa đơn.");
            return Ok(invoice);
        }

        /// <summary> Hủy bỏ hóa đơn nếu có sai sót </summary>
        [HttpDelete("{id}")]
                public async Task<IActionResult> Delete(int id)
        {
            var invoice = await context.Invoices.FindAsync(id);
            if (invoice == null) return NotFound("Không tìm thấy hóa đơn.");

            context.Invoices.Remove(invoice);
            await context.SaveChangesAsync();
            return Ok("Đã hủy hóa đơn.");
        }
    }
}