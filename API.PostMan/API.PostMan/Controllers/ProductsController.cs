using Microsoft.AspNetCore.Mvc;
using API.PostMan.Models;

namespace API.PostMan.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        // Danh sách sản phẩm lưu trong bộ nhớ (thay cho database)
        private static List<Product> _products = new List<Product>();
        private static int _nextId = 1;

        /// <summary>
        /// POST /api/products - Thêm mới sản phẩm
        /// </summary>
        [HttpPost]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            // Kiểm tra validation
            if (!ModelState.IsValid)
            {
                // Trả về danh sách lỗi validate
                var errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .Select(x => new
                    {
                        Field = x.Key,
                        Messages = x.Value!.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();

                return BadRequest(new
                {
                    Success = false,
                    Errors = errors
                });
            }

            // Gán ID tự động
            product.Id = _nextId++;
            _products.Add(product);

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, new
            {
                Success = true,
                Message = "Thêm sản phẩm thành công.",
                Data = product
            });
        }

        /// <summary>
        /// GET /api/products/{id} - Lấy thông tin sản phẩm theo ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            // Validate id phải là số nguyên dương
            if (id <= 0)
            {
                return BadRequest(new
                {
                    Success = false,
                    Errors = new[]
                    {
                        new
                        {
                            Field = "id",
                            Messages = new List<string> { "ID phải là số nguyên dương (lớn hơn 0)." }
                        }
                    }
                });
            }

            // Tìm sản phẩm theo ID
            var product = _products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound(new
                {
                    Success = false,
                    Message = $"Không tìm thấy sản phẩm với ID = {id}."
                });
            }

            return Ok(new
            {
                Success = true,
                Data = product
            });
        }

        /// <summary>
        /// GET /api/products - Lấy danh sách tất cả sản phẩm (bonus)
        /// </summary>
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            return Ok(new
            {
                Success = true,
                Data = _products
            });
        }
    }
}
