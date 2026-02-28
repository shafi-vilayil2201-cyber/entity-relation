using Microsoft.AspNetCore.Mvc;
using Entity.Data;
using Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace Entity.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController (AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var product = await _context.Products.ToListAsync();
            return Ok(product);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _context.Products.FindAsync(id);
            return Ok(result);
        }
        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }
        [HttpPut]
        public async Task<IActionResult> Update(int id,Product updated)
        {
            var product = await _context.Products.FindAsync(id);

            if(product == null)
                return NotFound();
            
            product.Name = updated.Name;
            product.Price = updated.Price;

            await _context.SaveChangesAsync();

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id )
        {
            var product = await _context.Products.FindAsync(id);

            if(product == null)
                return NotFound();
            
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok("Deleted");
        }

        [HttpGet("sp-product")]
        public async Task<IActionResult> GetFromProcedure()
        {
            var product = await _context.Products.FromSqlRaw("Exec sp_GetProducts")
                    .ToListAsync();
            
            return Ok(product);
        }

        [HttpPost("sp-create")]
        public async Task<IActionResult> CreateProcedure(Product product)
        {
            await _context.Database.ExecuteSqlRawAsync(
                "Exec sp_CreateProduct @Name, @Price",
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Price", product.Price)
            );
            return Ok(product);
        }

        [HttpPost("tramnsaction")]
        public async Task<IActionResult> CreateProductWithOrder()
        {
            using var transaction = 
                    await _context.Database.BeginTransactionAsync();
            try 
            {
                    var newProduct = new Product
                    {
                        Name = "Transactional Product",
                        Price = 1000
                    };

                    _context.Products.Add(newProduct);
                    await _context.SaveChangesAsync();

                    var order = new Order
                    {
                        Product = newProduct,
                        Quantity = 2
                    };

                    _context.Orders.Add(order);
                    await _context.SaveChangesAsync();

                    await transaction.CommitAsync();

                    return Ok("Transaction Success");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return BadRequest(ex.Message);
            }
        }
        
    }
}