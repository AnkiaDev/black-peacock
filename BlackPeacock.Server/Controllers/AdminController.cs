using BlackPeacock.Server.Data;
using BlackPeacock.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlackPeacock.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IWebHostEnvironment _env;

        public AdminController(ApplicationDbContext context, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager, IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
            _env = env;
        }

        // --- Auth ---

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginModel model)
        {
            var result = await _signInManager.PasswordSignInAsync(model.Username, model.Password, true, false);
            if (result.Succeeded) return Ok();
            return Unauthorized();
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return Ok();
        }

        [HttpGet("user")]
        public ActionResult<string> GetUser()
        {
            if (User.Identity?.IsAuthenticated ?? false) return Ok(User.Identity.Name);
            return Unauthorized();
        }

        // --- Products (Admin Only) ---

        [Authorize]
        [HttpGet("products")]
        public async Task<ActionResult<List<Product>>> GetAllProducts()
        {
            return await _context.Products.ToListAsync();
        }

        [Authorize]
        [HttpPost("products")]
        public async Task<IActionResult> AddProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [Authorize]
        [HttpPut("products")]
        public async Task<IActionResult> UpdateProduct(Product product)
        {
            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        // --- Image Upload ---
        [Authorize]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0) return BadRequest("No file uploaded");

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var filePath = Path.Combine(_env.WebRootPath, "images", "products", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok($"images/products/{fileName}");
        }

        // --- Content ---
        [Authorize]
        [HttpPut("content")]
        public async Task<IActionResult> UpdateContent(HomePageContent content)
        {
            _context.Entry(content).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok();
        }

        // --- Orders ---
        [Authorize]
        [HttpGet("orders")]
        public async Task<ActionResult<List<Order>>> GetOrders()
        {
            return await _context.Orders.Include(o => o.Items).OrderByDescending(o => o.OrderDate).ToListAsync();
        }

        [Authorize]
        [HttpPut("orders/{id}/ship")]
        public async Task<IActionResult> MarkShipped(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return NotFound();
            order.IsShipped = true;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}