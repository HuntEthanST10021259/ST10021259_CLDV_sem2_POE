using Microsoft.AspNetCore.Mvc;
using ABCRetailers.Models;
using ABCRetailers.Services;

namespace ABCRetailers.Controllers
{
    public class OrderController : Controller
    {
        private readonly IAzureStorageService _storageService;

        public OrderController(IAzureStorageService storageService)
        {
            _storageService = storageService;
        }

        // INDEX - list all orders
        public async Task<IActionResult> Index()
        {
            var orders = await _storageService.GetAllEntitiesAsync<Order>();

            // Remove the problematic conversion - let the model handle it
            // The decimal properties in the model will automatically convert from the stored double values

            return View(orders);
        }



        // CREATE GET
        public async Task<IActionResult> Create()
        {
            // optionally, fetch customers and products for dropdowns
            ViewBag.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
            ViewBag.Products = await _storageService.GetAllEntitiesAsync<Product>();
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            if (string.IsNullOrEmpty(order.CustomerId))
                ModelState.AddModelError("CustomerId", "Customer must be selected");
            if (string.IsNullOrEmpty(order.ProductId))
                ModelState.AddModelError("ProductId", "Product must be selected");
            if (order.Quantity < 1)
                ModelState.AddModelError("Quantity", "Quantity must be at least 1");

            if (ModelState.IsValid)
            {
                try
                {
                    // Fetch Product from server
                    var product = await _storageService.GetEntityAsync<Product>("Product", order.ProductId);
                    if (product == null)
                    {
                        ModelState.AddModelError("", "Selected product not found");
                        ViewBag.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
                        ViewBag.Products = await _storageService.GetAllEntitiesAsync<Product>();
                        return View(order);
                    }

                    // 🔹 Overwrite server-side: always calculate prices here
                    order.ProductName = product.ProductName;
                    order.UnitPrice = product.Price; // <-- always set here
                    order.TotalPrice = product.Price * order.Quantity; // <-- always calculate here

                    // Fetch Customer username
                    var customer = await _storageService.GetEntityAsync<Customer>("Customer", order.CustomerId);
                    if (customer != null)
                        order.Username = customer.Username;

                    // Ensure UTC
                    order.OrderDate = DateTime.SpecifyKind(order.OrderDate, DateTimeKind.Utc);

                    await _storageService.AddEntityAsync(order);

                    TempData["Success"] = $"Order '{order.OrderId}' created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error creating order: {ex.Message}");
                }
            }

            ViewBag.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
            ViewBag.Products = await _storageService.GetAllEntitiesAsync<Product>();
            return View(order);
        }





        // EDIT GET
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null)
                return NotFound();

            ViewBag.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
            ViewBag.Products = await _storageService.GetAllEntitiesAsync<Product>();
            return View(order);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var originalOrder = await _storageService.GetEntityAsync<Order>(order.PartitionKey, order.RowKey);
                    if (originalOrder == null)
                        return NotFound();

                    originalOrder.CustomerId = order.CustomerId;
                    originalOrder.Username = order.Username;
                    originalOrder.ProductId = order.ProductId;
                    originalOrder.ProductName = order.ProductName;
                    originalOrder.Quantity = order.Quantity;
                    originalOrder.UnitPrice = order.UnitPrice;
                    originalOrder.TotalPrice = order.Quantity * order.UnitPrice;
                    originalOrder.Status = order.Status;

                    await _storageService.UpdateEntityAsync(originalOrder);
                    TempData["Success"] = $"Order '{originalOrder.OrderId}' updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Error updating order: {ex.Message}");
                }
            }
            ViewBag.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
            ViewBag.Products = await _storageService.GetAllEntitiesAsync<Product>();
            return View(order);
        }

        // DELETE GET - Show confirmation page
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null)
                return NotFound();

            return View(order);
        }

        // DELETE POST - Actually delete the order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _storageService.DeleteEntityAsync<Order>("Order", id);
                TempData["Success"] = "Order deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting order: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        // Optional AJAX endpoint for real-time product price
        [HttpGet]
        public async Task<JsonResult> GetProductPrice(string productId)
        {
            var product = await _storageService.GetEntityAsync<Product>("Product", productId);
            if (product == null)
                return Json(0);

            return Json(product.Price);
        }
    }
}
