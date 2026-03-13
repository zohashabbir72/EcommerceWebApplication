using EcommerceMVC.Models;
using EcommerceMVC.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace EcommerceMVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        // ONLY ONE Index method with all parameters optional
        [HttpGet]
        public async Task<IActionResult> Index(
            string category = null,
            string search = null,
            int page = 1,
            int pageSize = 6)
        {
            try
            {
                // Get paginated products
                var products = await _productRepository.GetProductsPaginated(page, pageSize, category, search);

                // Get total count for pagination
                var totalProducts = await _productRepository.GetTotalProductsCount(category, search);

                // Get all categories for filter sidebar
                ViewBag.Categories = await _productRepository.GetAllCategories();

                // Set ViewBag values for view
                ViewBag.CurrentCategory = category;
                ViewBag.SearchTerm = search;
                ViewBag.CurrentPage = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalPages = (int)Math.Ceiling((double)totalProducts / pageSize);
                ViewBag.TotalProducts = totalProducts;

                return View(products);
            }
            catch (System.Exception ex)
            {
                // Log error if needed
                ViewBag.ErrorMessage = "Error loading products: " + ex.Message;
                return View(new List<Product>());
            }
        }

        // GET: /products/details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var product = await _productRepository.GetProductById(id);
                if (product == null)
                {
                    return NotFound();
                }

                // Get related products from same category
                var relatedProducts = await _productRepository.GetProductsByCategory(product.Category);
                ViewBag.RelatedProducts = relatedProducts;

                return View(product);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading product details: " + ex.Message;
                return RedirectToAction("Index");
            }
        }
        // GET: /products/category/Electronics (convenience method)
        [HttpGet("products/category/{category}")]
        public async Task<IActionResult> Category(string category, int page = 1, int pageSize = 6)
        {
            return await Index(category, null, page, pageSize);
        }

        [HttpGet]
        public async Task<IActionResult> SearchAjax(string query, string category = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
                {
                    return PartialView("_SearchResults", new List<Product>());
                }

                var products = await _productRepository.SearchProducts(query, category);
                ViewBag.Query = query;
                ViewBag.Category = category;

                return PartialView("_SearchResults", products);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message });
            }
        }
    }
}