using Microsoft.AspNetCore.Mvc;
using ABCRetailers.Models;
using ABCRetailers.Services;

namespace ABCRetailers.Controllers
{
    public class CustomerController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public CustomerController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // INDEX - list all customers
        public async Task<IActionResult> Index()
        {
            var customers = await _storageService.GetAllEntitiesAsync<Customer>();
            return View(customers);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _storageService.AddEntityAsync(customer);
                    TempData["Success"] = $"Customer '{customer.FirstName} {customer.LastName}' created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating customer: {ex.Message}");
                }
            }
            return View(customer);
        }

        // EDIT GET
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>("Customer", id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var originalCustomer = await _storageService.GetEntityAsync<Customer>(customer.PartitionKey, customer.RowKey);
                    if (originalCustomer == null)
                        return NotFound();

                    originalCustomer.FirstName = customer.FirstName;
                    originalCustomer.LastName = customer.LastName;
                    originalCustomer.Username = customer.Username;
                    originalCustomer.Email = customer.Email;
                    originalCustomer.ShippingAddress = customer.ShippingAddress;

                    await _storageService.UpdateEntityAsync(originalCustomer);
                    TempData["Success"] = $"Customer '{originalCustomer.FirstName} {originalCustomer.LastName}' updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating customer: {ex.Message}");
                }
            }
            return View(customer);
        }

        // DELETE GET - Show confirmation page
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>("Customer", id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // DELETE POST - Actually delete the customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _storageService.DeleteEntityAsync<Customer>("Customer", id);
                TempData["Success"] = "Customer deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting customer: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        // DETAILS (optional)
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var customer = await _storageService.GetEntityAsync<Customer>("Customer", id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }
    }
}