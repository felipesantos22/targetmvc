using Microsoft.AspNetCore.Mvc;
using Target.Application.Services;

namespace Target.Web.Areas.Customer.Controllers;

[Area("Customer")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    
    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> Details(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return View(customer);
    }
}