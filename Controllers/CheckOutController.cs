using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using Demo.Models;
using QRCodeGeneratorHelper.Helper.QRCodeGeneratorHelper;
using Stripe.Climate;
using System.Net.Mail;
using System.Net.Mime;
using QRCoder;
using Microsoft.EntityFrameworkCore;

namespace Demo.Controllers;

public class CheckOutController : Controller
{

    private readonly DB db;
    private readonly IWebHostEnvironment en;
    private readonly Helper hp;
    private readonly IQRCodeGeneratorHelper qRCodeGeneratorHelper;

    public CheckOutController(DB db, IWebHostEnvironment en, Helper hp, IQRCodeGeneratorHelper qRCodeGeneratorHelper)
    {
        this.db = db;
        this.en = en;
        this.hp = hp;
        this.qRCodeGeneratorHelper = qRCodeGeneratorHelper;
    }

    // POST: Product/UpdateCart
    [HttpPost]
    public IActionResult UpdateCart(string snacksId, int quantity)
    {
        // TODO
        var cart = hp.GetCart();

        if (quantity >= 1 && quantity <= 10)
        {
            // TODO
            cart[snacksId] = quantity;
        }
        else
        {
            // TODO     
            cart.Remove(snacksId);
        }

        // TODO
        hp.SetCart(cart);
        return Redirect(Request.Headers.Referer.ToString());
    }

    // GET: Product/Index
    public IActionResult Index()
    {
        // TODO
        ViewBag.Cart = hp.GetCart();
        var m = db.Snacks;

        if (Request.IsAjax()) return PartialView("_Index", m);

        return View(m);
    }

    // GET: Product/ShoppingCart
    public IActionResult ShoppingCart()
    {
        // TODO
        var cart = hp.GetCart();
        var m = db.Snacks.Where(s => cart.Keys.Contains(s.SnackId)).Select(s => new CartItem
        {
            Snack = s,
            Quantity = cart[s.SnackId],
            Subtotal = s.SnackPrice * cart[s.SnackId],
        });

        if (Request.IsAjax()) return PartialView("_ShoppingCart", m);

        return View(m);
    }


    [HttpPost]
    public IActionResult Checkout()
    {
        // 1. Check if shopping cart is empty
        var cart = hp.GetCart();
        if (cart.Count() == 0) return RedirectToAction("ShoppingCart");

        // 2. Create parent SnackOrder
        var person = db.Persons.FirstOrDefault(p => p.Email == User.Identity.Name);
        if (person == null)
        {
            // Handle case where the person is not found
            return RedirectToAction("Error", new { message = "User not found in the system." });
        }
        var snackOrder = new SnackOrder
        {
            Date = DateTime.Today.ToDateOnly(),
            Paid = false,
            MemberEmail = User.Identity!.Name!,
            Status = "not claimed",
            PersonId= person.PersonId
        };
        db.SnackOrders.Add(snackOrder);
        db.SaveChanges();

        // 3. Add items to SnackItems table
        foreach (var (snackId, quantity) in cart)
        {
            // Retrieve the price of the snack from the database or other source
            var snack = db.Snacks.Find(snackId); // Replace "Snacks" with your actual snack table name
            if (snack == null) continue; // Ensure the snack exists

            var totalPrice = snack.SnackPrice * quantity; // Calculate total price

            var snackItem = new SnackItem
            {
                SnackOrderId = snackOrder.SnackOrderId,
                SnackId = snackId,
                Quantity = quantity,
                totalprice = totalPrice // Store the total price
            };

            db.SnackItems.Add(snackItem);
        }
        db.SaveChanges();

        // 4. Prepare Stripe Session options
        var domain = "https://localhost:7023/";
        var options = new SessionCreateOptions
        {
            SuccessUrl = domain + "CheckOut/OrderConfirmation?sessionId={CHECKOUT_SESSION_ID}",
            CancelUrl = domain + "CheckOut/Failed",
            LineItems = new List<SessionLineItemOptions>(),
            Mode = "payment"
        };

        foreach (var (snackId, quantity) in cart)
        {
            var snack = db.Snacks.Find(snackId);
            if (snack == null || quantity <= 0) continue;

            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(snack.SnackPrice * 100),
                    Currency = "myr",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = snack.SnackName
                    }
                },
                Quantity = quantity
            });
        }

        // 5. Create Stripe Session
        var service = new SessionService();
        Session session = service.Create(options);

        // Store session ID in the SnackOrder
        snackOrder.StripeSessionId = session.Id;
        db.SaveChanges();

        // Clear shopping cart and redirect to Stripe payment page
        hp.SetCart();
        Response.Headers.Add("Location", session.Url);
        return new StatusCodeResult(303);
    }




    public IActionResult OrderConfirmation(string sessionId)
    {
        if (string.IsNullOrEmpty(sessionId))
        {
            return View("Failed");
        }

        var sessionService = new SessionService();
        Session session = sessionService.Get(sessionId);

        if (session.PaymentStatus == "paid")
        {
            // Fetch the SnackOrder using the Stripe session ID
            var snackOrder = db.SnackOrders
                               .Include(o => o.SnackItems) // Include related SnackItems
                               .ThenInclude(i => i.Snack)  // Include related Snacks
                               .SingleOrDefault(o => o.StripeSessionId == sessionId);

            if (snackOrder != null)
            {
                snackOrder.Paid = true;
                db.SaveChanges();

                // Fetch the SnackId(s) from the related SnackItems
                var snackIds = snackOrder.SnackItems.Select(i => i.SnackId).ToList();

                //// Generate and send receipt email
                SendEReceiptWithQrCode(snackOrder);

                return RedirectToAction("Success", new { snackIds = string.Join(",", snackIds) });
            }
        }

        return View("Failed");
    }


    public IActionResult Success(int id)
    {
        ViewBag.Id = id;
        return View();
    }

    public IActionResult Failed()
    {
        return View();
    }

    [HttpPost]
    public IActionResult QRgenerator(string text)
    {
        if (string.IsNullOrEmpty(text))
            return BadRequest("Invalid input");

        // Generate the QR Code
        byte[] QRCodeAsBytes = qRCodeGeneratorHelper.GenerateQRCode(text);
        string QRCodeAsImageBase64 = $"data:image/png;base64,{Convert.ToBase64String(QRCodeAsBytes)}";

        // Pass the model to the Success view
        GenerateQRCodeViewModel model = new GenerateQRCodeViewModel
        {
            QRCodeImageUrl = QRCodeAsImageBase64
        };

        return View("Success", model); // Return the Success.cshtml view
    }


    private void SendEReceiptWithQrCode(SnackOrder snackOrder)
    {
        // Fetch the user's email from the Users table
        var user = db.Persons.SingleOrDefault(u => u.Email == snackOrder.MemberEmail);

        if (user == null || string.IsNullOrEmpty(user.Email))
        {
            // Handle case where user is not found or email is missing
            throw new Exception("User or email not found for this order.");
        }

        var emailVM = new EmailVM
        {
            Email = user.Email,
            Subject = $"E-Receipt with QR Code for Order #{snackOrder.SnackOrderId}",
            Body = GenerateEmailBody(snackOrder),
            IsBodyHtml = true
        };

        // Construct email
        var mail = new MailMessage
        {
            Subject = emailVM.Subject,
            Body = emailVM.Body,
            IsBodyHtml = emailVM.IsBodyHtml
        };

        mail.To.Add(new MailAddress(emailVM.Email, user.Name ?? "Valued Customer"));

        // Generate QR Code
        var qrContent = $"Order ID: {snackOrder.SnackOrderId}, Date: {snackOrder.Date:yyyy-MM-dd}";
        var qrCodeBytes = GenerateQrCodeBytes(qrContent);

        // Attach QR code as a file
        var qrAttachment = new Attachment(new MemoryStream(qrCodeBytes), "QRCode.png", MediaTypeNames.Image.Png);
        mail.Attachments.Add(qrAttachment);

        // Send email
        hp.SendEmail(mail);


    }

    private byte[] GenerateQrCodeBytes(string qrContent)
    {
        var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
        var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20); // Returns byte array
    }

    private string GenerateEmailBody(SnackOrder snackorder)
    {
        var total = db.SnackItems
         .Where(item => item.SnackOrderId == snackorder.SnackOrderId) // Filter by the current order
         .Join(
             db.Snacks,
             item => item.SnackId, // Foreign key in SnackItem
             snack => snack.SnackId, // Primary key in Snack
             (item, snack) => new
             {
                 snack.SnackPrice,
                 item.Quantity
             }
         )
         .Sum(x => x.SnackPrice * x.Quantity); // Calculate the total

        return $@"
    <!DOCTYPE html>
    <html>
    <head>
        <style>
            body {{
                font-family: Arial, sans-serif;
                line-height: 1.6;
                color: #333;
                margin: 0;
                padding: 0;
            }}
            h1 {{
                color: #4CAF50;
            }}
            p {{
                font-size: 14px;
                margin: 10px 0;
            }}
            ul {{
                list-style-type: none;
                padding: 0;
            }}
            li {{
                margin-bottom: 8px;
            }}
            strong {{
                color: #000;
            }}
            .footer {{
                font-size: 12px;
                color: #888;
                margin-top: 20px;
            }}
        </style>
    </head>
    <body>
        <h1>Thank you for your purchase!</h1>
        <p>Your order <strong>#{snackorder.SnackOrderId}</strong> has been successfully processed.</p>
        <p><strong>Order Details:</strong></p>
        <ul>
            <li>Order Date: {snackorder.Date:yyyy-MM-dd}</li>
            <li>Total: {total:C}</li>
        </ul>
        <p>A QR code for your order has been attached to this email. Please present it when needed.</p>
        <p>We hope to see you again soon!</p>
        <div class='footer'>
            <p>&copy; 2024 Your Company. All rights reserved.</p>
        </div>
    </body>
    </html>
    ";
    }


    // POST: Home/Email
    [HttpPost]
    public IActionResult Email(EmailVM vm)
    {
        if (ModelState.IsValid)
        {
            // Construct email
            var mail = new MailMessage();
            mail.To.Add(new MailAddress(vm.Email, "My Lovely"));
            mail.Subject = vm.Subject;
            mail.Body = vm.Body;
            mail.IsBodyHtml = vm.IsBodyHtml;

            // File attachment (optional)
            var path = Path.Combine(en.ContentRootPath, "Secret.pdf");
            var att = new Attachment(path);
            mail.Attachments.Add(att);

            // Send email
            hp.SendEmail(mail);

            TempData["Info"] = "Email sent.";
            return RedirectToAction();
        }

        return View(vm);
    }


    public IActionResult Order()
    {
        //TODO
        var m = db.SnackOrders.Include(o => o.SnackItems).ThenInclude(ol => ol.Snack).Where(o => o.MemberEmail == User.Identity!.Name).OrderByDescending(o => o.SnackOrderId);

        return View(m);
    }

    public IActionResult OrderDetail(int id)
    {
        // Fetch the order, including related data
        var m = db.SnackOrders.Include(o => o.SnackItems)
            .ThenInclude(ol => ol.Snack)
            .FirstOrDefault(o => o.SnackOrderId == id && o.MemberEmail == User.Identity!.Name);

        if (m == null)
            return RedirectToAction("Order");

        // Generate QR Code only if the order is paid
        if (m.Paid)
        {
            string qrCodeText = $"Order ID: {m.SnackOrderId}";
            byte[] qrCodeBytes = qRCodeGeneratorHelper.GenerateQRCode(qrCodeText);
            string qrCodeBase64 = $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";

            // Pass the QR Code URL to the view
            ViewBag.QRCodeImageUrl = qrCodeBase64;
        }

        return View(m);
    }
    [HttpPost]
    public IActionResult ClaimOrder([FromBody] ClaimOrderRequest request)
    {
        if (request == null || string.IsNullOrEmpty(request.QrCodeText))
            return BadRequest("Invalid QR code data.");

        // Extract order ID or other details from QR code text
        var orderId = ExtractOrderIdFromQRCode(request.QrCodeText);

        // Find the order in the database
        var order = db.SnackOrders.FirstOrDefault(o => o.SnackOrderId == orderId);

        if (order == null)
            return NotFound("Order not found.");

        if (order.Status == "claimed")
            return BadRequest("Order is already claimed.");

        // Update order status
        order.Status = "claimed";
        db.SaveChanges();

        return Ok(new { message = "Order status updated successfully." });
    }

    // Helper method to extract order ID (based on your QR code text format)
    private int ExtractOrderIdFromQRCode(string qrCodeText)
    {
        // Assuming the QR code text contains "Order ID: {id}"
        var match = System.Text.RegularExpressions.Regex.Match(qrCodeText, @"Order ID: (\d+)");
        if (match.Success)
            return int.Parse(match.Groups[1].Value);

        throw new Exception("Invalid QR code format.");
    }

    // Model for the request
    public class ClaimOrderRequest
    {
        public string QrCodeText { get; set; }
    }


  

    [HttpPost]
    public IActionResult ReCheckout(int orderId)
    {
        // Retrieve the specified unpaid order
        var order = db.SnackOrders.Include(o => o.SnackItems)
                             .ThenInclude(ol => ol.Snack)
                             .FirstOrDefault(o => o.SnackOrderId == orderId && !o.Paid);

        if (order == null || !order.SnackItems.Any())
        {
            return RedirectToAction("ShoppingCart"); // Redirect if no valid order or no order lines
        }

        // 2. Setup Stripe Session options
        var domain = "https://localhost:7023/";
        var options = new SessionCreateOptions
        {
            SuccessUrl = domain + "CheckOut/OrderConfirmation?sessionId={CHECKOUT_SESSION_ID}",
            CancelUrl = domain + "CheckOut/Failed",
            LineItems = new List<SessionLineItemOptions>(),
            Mode = "payment"
        };

        // Add OrderLine details to Stripe LineItems
        foreach (var orderLine in order.SnackItems)
        {
            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(orderLine.Snack.SnackPrice * 100), // Convert price to cents
                    Currency = "myr",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = orderLine.Snack.SnackName // Product name from navigation property
                    }
                },
                Quantity = orderLine.Quantity
            });
        }

        // 3. Create Stripe Session
        var service = new SessionService();
        Session session = service.Create(options);

        // Store Session ID in Order
        order.StripeSessionId = session.Id;
        db.SaveChanges(); // Save updated order with StripeSessionId

        // Redirect user to the Stripe-hosted payment page
        Response.Headers.Add("Location", session.Url);
        return new StatusCodeResult(303);
    }

}
