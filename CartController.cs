using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductManager.Data;
using ProductManager.Models;

namespace ProductManager.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _db;

        public CartController(AppDbContext db)
        {
            _db = db;
        }

        // --- Hàm lấy / lưu Cart trong Session ---
        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetString("CART");
            if (cart == null) return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(cart)!;
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetString("CART", JsonConvert.SerializeObject(cart));
        }

        // -------------------------------
        // 1️⃣ Hiển thị giỏ hàng
        // -------------------------------
        public IActionResult Index()
        {
            var cart = GetCart();
            return View(cart);
        }

        // -------------------------------
        // 2️⃣ Thêm vào giỏ
        // -------------------------------
        public IActionResult AddToCart(int id)
        {
            var product = _db.Products.Find(id);
            if (product == null) return NotFound();

            var cart = GetCart();

            var item = cart.FirstOrDefault(s => s.ProductId == id);
            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = id,
                    NamePro = product.NamePro,
                    Price = product.Price,
                    Quantity = 1,
                    ImagePro = product.ImagePro
                });
            }
            else
            {
                item.Quantity += 1;
            }

            SaveCart(cart);
            return RedirectToAction("Index");
        }

        // -------------------------------
        // 3️⃣ Sửa số lượng
        // -------------------------------
        [HttpPost]
        public IActionResult UpdateQuantity(int id, int quantity)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        // -------------------------------
        // 4️⃣ Xoá khỏi giỏ
        // -------------------------------
        public IActionResult Remove(int id)
        {
            var cart = GetCart();

            var item = cart.FirstOrDefault(x => x.ProductId == id);
            if (item != null)
            {
                cart.Remove(item);
                SaveCart(cart);
            }

            return RedirectToAction("Index");
        }

        // -------------------------------
        // 5️⃣ Mua ngay (thêm vào giỏ + chuyển đến giỏ hàng)
        // -------------------------------
        public IActionResult BuyNow(int id)
        {
            return AddToCart(id);
        }

        // -------------------------------
        // 6️⃣ Thanh toán
        // -------------------------------
        public IActionResult Checkout()
        {
            var cart = GetCart();
            var cart1 = HttpContext.Session.GetObjectFromJson<List<CartItem>>("Cart") 
               ?? new List<CartItem>();

            if (!cart.Any())
            {
                TempData["Message"] = "Giỏ hàng trống!";
                return RedirectToAction("Index");
            }
        // Copy giỏ hàng để hiển thị hóa đơn
            var model = cart.ToList();

        // Xóa giỏ hàng sau khi thanh toán
            HttpContext.Session.Remove("CART");

            return View(cart);
        }

    }
}
