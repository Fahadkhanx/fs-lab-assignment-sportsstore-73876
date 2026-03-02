using Microsoft.AspNetCore.Mvc;
using SportsStore.Models;

namespace SportsStore.Controllers {

    public class OrderController : Controller {
        private readonly IOrderRepository _repository;
        private readonly Cart _cart;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderRepository repoService, Cart cartService, ILogger<OrderController> logger)
        {
            _repository = repoService;
            _cart = cartService;
            _logger = logger;
        }

        public ViewResult Checkout()
        {
            _logger.LogInformation("Checkout page displayed. Cart line count: {LineCount}", _cart.Lines.Count());
            return View(new Order());
        }

        [HttpPost]
        public IActionResult Checkout(Order order)
        {
            if (_cart.Lines.Count() == 0)
            {
                _logger.LogWarning("Checkout attempted with empty cart");
                ModelState.AddModelError("", "Sorry, your cart is empty!");
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Checkout validation failed. Errors: {Errors}",
                    string.Join("; ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                return View(order);
            }

            order.Lines = _cart.Lines.ToArray();
            _repository.SaveOrder(order);
            _cart.Clear();

            _logger.LogInformation("Order created successfully. OrderId: {OrderId}", order.OrderID);

            return RedirectToPage("/Completed", new { orderId = order.OrderID });
        }
    }
}
