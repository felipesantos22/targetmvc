using Microsoft.AspNetCore.Mvc;

namespace Target.Web.Areas.Product.Controllers;

public class CustomerController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}