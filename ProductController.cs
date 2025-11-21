using Microsoft.AspNetCore.Mvc;
using ProductManager.Data;
using ProductManager.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ProductManager.Controllers
{
    [Authorize]// chỉ đăng nhập mới sửa/xóa
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        // 📋 Danh sách sản phẩm
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var products = await _db.Products.ToListAsync();
            return View(products);
        }
        // ➕ Thêm mới sản phẩm
        public IActionResult Create()
        {
            return View(new Product());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ImagePath != null)
                {
                    var uploads = Path.Combine(_env.WebRootPath, "images");
                    Directory.CreateDirectory(uploads);
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImagePath.FileName);
                    var filePath = Path.Combine(uploads, fileName);
                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        await product.ImagePath.CopyToAsync(fs);
                    }
                    product.ImagePro = "/images/" + fileName;
                }
                _db.Products.Add(product);
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(product);
        }
        // ✏️ Sửa sản phẩm
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product model)
        {
            if (id != model.IDPro) return BadRequest();
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();

            if (ModelState.IsValid)
            {
                product.NamePro = model.NamePro;
                product.DecriptionPro = model.DecriptionPro;
                product.Price = model.Price;
                // Nếu có ảnh mới thì thay thế
                if (model.ImagePath != null)
                {
                    string uploads = Path.Combine(_env.WebRootPath, "images");
                    Directory.CreateDirectory(uploads);

                    string fileName = Guid.NewGuid() + Path.GetExtension(model.ImagePath.FileName);
                    string filePath = Path.Combine(uploads, fileName);

                    using (var fs = new FileStream(filePath, FileMode.Create))
                    {
                        await model.ImagePath.CopyToAsync(fs);
                    }

                    product.ImagePro = "/images/" + fileName;
                }

                await _db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(model);
        }
        // 🗑 Xoá sản phẩm
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null) return NotFound();
            try
            {
               _db.Products.Remove(product);
               await _db.SaveChangesAsync();
               return RedirectToAction("Index");
            }
            catch (DbUpdateException)
            {
             // ❌ Nếu lỗi ràng buộc khóa ngoại, hiển thị thông báo
             ViewBag.ErrorMessage = "Không thể xóa sản phẩm này, sản phẩm đang được sử dụng.";
             return View(product);
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product != null)
            {
                _db.Products.Remove(product);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
