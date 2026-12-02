using Microsoft.AspNetCore.Mvc;
using Target.Application.Services;
using Target.Domain.Entities;

namespace Target.Web.Areas.Product.Controllers;

[Area("Product")]
public class ProductController : Controller
{
    private readonly IProductService _productService;

    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    // GET: Product/Product
    public async Task<IActionResult> Index()
    {
        var products = await _productService.GetAllAsync();

        return View(products);
    }

    // GET: Product/Product/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // GET: Product/Product/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Product/Product/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductEntitie product)
    {
        if (!ModelState.IsValid)
            return View(product);

        await _productService.AddAsync(product);

        return RedirectToAction(nameof(Index));
    }

    // GET: Product/Product/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _productService.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // POST: Product/Product/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ProductEntitie product)
    {
        if (!ModelState.IsValid)
            return View(product);

        await _productService.UpdateAsync(product);

        return RedirectToAction(nameof(Index));
    }

    // POST: Product/Product/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _productService.DeleteAsync(id);

        return RedirectToAction(nameof(Index));
    }
}