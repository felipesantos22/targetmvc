using Microsoft.AspNetCore.Mvc;
using Target.Application.Services;
using Target.Domain.Entities;

namespace Target.Web.Areas.Customer.Controllers;

[Area("Customer")]
public class CustomerController : Controller
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    public async Task<IActionResult> Index()
    {
        var customer = await _customerService.GetAllAsync();

        return View(customer);
    }


    public async Task<IActionResult> Details(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return View(customer);
    }


    public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CustomerEntitie customerEntitie)
    {
        if (!ModelState.IsValid)
            return View(customerEntitie);

        await _customerService.AddAsync(customerEntitie);

        return RedirectToAction(nameof(Index));
    }


    public async Task<IActionResult> Edit(int id)
    {
        var customer = await _customerService.GetByIdAsync(id);

        if (customer == null)
            return NotFound();

        return View(customer);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CustomerEntitie customerEntitie)
    {
        if (!ModelState.IsValid)
            return View(customerEntitie);

        await _customerService.UpdateAsync(customerEntitie);

        return RedirectToAction(nameof(Index));
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _customerService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}