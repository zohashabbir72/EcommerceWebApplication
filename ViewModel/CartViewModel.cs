using Microsoft.AspNetCore.Mvc;

namespace EcommerceMVC.ViewModels
{
    public class CartViewModel : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
