using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using Demo.Models;

namespace Demo.Controllers
{
    public class CheckOutController : Controller
    {
        public IActionResult Index()
        {
            List<ProductEntity> productList = new List<ProductEntity>();

            productList = new List<ProductEntity>
            {
                new ProductEntity{
                Product="Tommy Hilfiger",
                Rate=1500,
                Quantity=2,
                ImagePath="images/1.jpg"
                },
            };
            return View(productList);
        }

        public IActionResult OrderConfirmation()
        {
            var service = new SessionService();
            Session session = service.Get(TempData["Session"].ToString());
            if (session.PaymentStatus == "paid")
            {
                var transaction=session.PaymentIntent.ToString();
                return View("Sucess");
            }
            return View("Login");
        }

        public IActionResult Success()
        {
            return View();
        }
        public IActionResult CheckOut()
        {
            List<ProductEntity> productList = new List<ProductEntity>();

            productList = new List<ProductEntity>
            {
                new ProductEntity{
                Product="Tommy Hilfiger",
                Rate=1500,
                Quantity=2,
                ImagePath="images/1.jpg"
                },
            };

            var domain = "http://localhost:7023/";

            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + $"CheckOut/OrderConfirmation",
                CancelUrl=domain+"CheckOut/Login",
                LineItems=new List<SessionLineItemOptions>(),
                Mode="payment"
            };


            foreach (var item in productList)
            {
                var sessionListItem = new SessionLineItemOptions
                {
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        UnitAmount = (long)(item.Rate * item.Quantity),
                        Currency = "myr",
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = item.Product.ToString(),
                        }
                    },
                    Quantity = item.Quantity

                };
                options.LineItems.Add(sessionListItem);
            }
            var service=new SessionService();
            Session session = service.Create(options);

            TempData["Session"] = session.Id;
            Response.Headers.Add("Location",session.Url);

            return new StatusCodeResult(303);
        }


            
    }
}
