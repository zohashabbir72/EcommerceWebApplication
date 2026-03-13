
using EcommerceMVC.Models;
using EcommerceMVC.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;

namespace EcommerceMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IHomeRepository _homeRepository;

        public HomeController(IProductRepository productRepository, IHomeRepository homeRepository)
        {
            _productRepository = productRepository;
            _homeRepository = homeRepository;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                // Saare products jo homepage pe chahiye
                FeaturedProducts = await _productRepository.GetFeaturedProducts(8),
                DealsAndOffers = await _productRepository.GetDealsAndOffers(5),
                RecommendedItems = await _productRepository.GetRecommendedItems(10),
                Categories = await _homeRepository.GetCategories(),
                Suppliers = await _homeRepository.GetSuppliers(),
                Services = await _homeRepository.GetServices(),
                ProductsByCategory = new Dictionary<string, IEnumerable<Product>>()
            };

            // Category ke hisaab se products
            var computerProducts = await _productRepository.GetProductsByCategory("Computer and tech", 4);
            viewModel.ProductsByCategory["Computer and tech"] = computerProducts;

            var homeProducts = await _productRepository.GetProductsByCategory("Home interiors", 4);
            viewModel.ProductsByCategory["Home interiors"] = homeProducts;

            var clothesProducts = await _productRepository.GetProductsByCategory("Clothes and wears", 4);
            viewModel.ProductsByCategory["Clothes and wears"] = clothesProducts;

            ViewBag.SubscriberCount = await _homeRepository.GetNewsletterSubscriberCount();
            //ViewBag.TotalProducts = await _productRepository.GetTotalProductsCount();

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> SubscribeNewsletter(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["NewsletterError"] = "Email is required";
                return RedirectToAction("Index");
            }

            var result = await _homeRepository.SubscribeNewsletter(email);
            if (result)
            {
                TempData["NewsletterSuccess"] = "Successfully subscribed to newsletter!";
            }
            else
            {
                TempData["NewsletterError"] = "Email already subscribed or error occurred";
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult SendInquiry(string product, string details, int quantity, string unit)
        {
            // Inquiry form submit
            TempData["InquirySuccess"] = "Inquiry sent successfully!";
            return RedirectToAction("Index");
        }
    }
}