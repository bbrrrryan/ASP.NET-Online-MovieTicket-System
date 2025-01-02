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
using System;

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
        try
        {
            var cart = hp.GetCart();

            if (string.IsNullOrEmpty(snacksId))
            {
                TempData["Info"] = "Invalid snack ID.";
                return RedirectToAction("/Home/Index");
            }

            if (cart == null)
            {
                cart = new Dictionary<string, int>();
            }

            if (quantity >= 1 && quantity <= 10)
            {
                cart[snacksId] = quantity;
            }
            else
            {
                if (cart.ContainsKey(snacksId))
                {
                    cart.Remove(snacksId);
                }
            }

            hp.SetCart(cart);

            var referer = Request.Headers.Referer.ToString();
            return Redirect(!string.IsNullOrEmpty(referer) ? referer : "/");
        }
        catch (Exception ex)
        {
            // log.Error("Error updating cart", ex);
            TempData["Info"] = "An error occurred while updating the cart. Please try again later.";
            return RedirectToAction("/Home/Index");
        }
    }


    // GET: Product/Index
    public IActionResult Index()
    {
        try
        {
            // 获取购物车数据
            var cart = hp.GetCart() ?? new Dictionary<string, int>();
            ViewBag.Cart = cart;

            // 获取商品数据
            var snacks = db?.Snacks;

            // 如果 snacks 为 null，返回错误页面
            if (snacks == null)
            {
                TempData["Info"] = "Unable to retrieve snacks from the database.";
                return View("Failed");
            }

            // 如果是 Ajax 请求，返回局部视图
            if (Request.IsAjax())
            {
                return PartialView("_Index", snacks);
            }

            // 返回完整的视图
            return View(snacks);
        }
        catch (Exception ex)
        {
            // 记录异常日志
            // log.Error("Error loading product index", ex);
            TempData["Info"] = "An error occurred while loading the products. Please try again later.";
            return View("Failed");
        }
    }


    // GET: Product/ShoppingCart
    public IActionResult ShoppingCart()
    {
        try
        {
            int personId = GetCurrentPersonId();
        var snackOrder = db.SnackOrders
                           .FirstOrDefault(so => so.PersonId == personId && so.Paid == false);

        if(snackOrder != null)
        {
            TempData["Info"] = "You have order pending to payment pls do payment first";
            return RedirectToAction("Order","CheckOut");
        }
        // Retrieve the cart (only snacks for this user)
        var cart = hp.GetCart();

            // Ensure cart is not null
            if (cart == null)
            {
                cart = new Dictionary<string, int>();
            }

            // Get snacks for the current user
            var snacks = db.Snacks
                .Where(s => cart.Keys.Contains(s.SnackId))
                .Select(s => new CartItem
                {
                    Snack = s,
                    Quantity = cart[s.SnackId],
                    Subtotal = s.SnackPrice * cart[s.SnackId],
                }).ToList();

        // Fetch seat reservations for the current user
        var groupedReservations = db.SeatReservations
         .Where(sr => sr.PersonId == personId  && !sr.IsReservation) // Filter by PersonId
         .Join(db.Tickets, sr => sr.TicketId, t => t.TicketId, (sr, t) => new { sr, t })
         .Join(db.ShowTimes, temp => temp.sr.ShowTimeId, st => st.ShowTimeId, (temp, st) => new { temp.sr, temp.t, st })
         .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.sr, temp.t, temp.st, m })
         .Join(db.Halls, temp => temp.st.HallId, h => h.HallId, (temp, h) => new { temp.sr, temp.t, temp.st, temp.m, h })
         .Join(db.Seats, temp => temp.sr.SeatId, s => s.SeatId, (temp, s) => new
         {
         temp.sr.ReservationId,
         temp.t.TicketId,
         temp.m.MovieName,
         temp.m.MoviePoster,
         temp.m.Price, // Add Price from Movie table
         temp.st.ShowDate,
         temp.h.Name,
         temp.sr.SeatId,
         temp.st.ShowTimeId,
         s.SeatRow, // SeatRow from Seats table
         s.SeatColumn // SeatColumn from Seats table
        })
         .GroupBy(x => new
         {
             x.MovieName,
             x.MoviePoster,
             x.ShowDate,
             x.Name, // Hall name
             x.ShowTimeId,
             x.Price // Include Price in the grouping key
         })
         .Select(g => new SeatReservationDetail
         {
             MovieName = g.Key.MovieName,
             MoviePhoto = g.Key.MoviePoster,
             ShowDate = g.Key.ShowDate,
             HallName = g.Key.Name,
             SeatRow = g.Select(x => x.SeatRow).ToList(), // Collect Seat Rows
             SeatColumn = g.Select(x => x.SeatColumn).ToList(), // Collect Seat Columns
             SeatPrice = g.Key.Price * g.Count() // Multiply the movie price by the seat count
         })
         .ToList();

            // Create the shopping cart view model
            var model = new ShoppingCartViewModel
            {
                Snacks = snacks,
                SeatReservations = groupedReservations
            };

            // Return partial view for AJAX or full view for normal requests
            if (Request.IsAjax())
                return PartialView("_ShoppingCart", model);

            return View(model);
        }
        catch (Exception ex)
        {
            // Log the error (you may want to log this exception)
            // log.Error("Error loading shopping cart", ex);

            TempData["Info"] = "An error occurred while loading your shopping cart. Please try again later.";
            return View("Failed");
        }
    }





    [HttpPost]
    public IActionResult Checkout()
    {
        // 1. Check if shopping cart is empty (snacks or tickets must exist)
        var cart = hp.GetCart();


        var person = db.Persons.FirstOrDefault(p => p.Email == User.Identity.Name);
      
        var tickets = db.SeatReservations
            .Where(sr => sr.PersonId == person.PersonId && !sr.IsReservation)
            .Join(db.ShowTimes, sr => sr.ShowTimeId, st => st.ShowTimeId, (sr, st) => new { sr, st })
            .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.sr, temp.st, m })
             .Join(db.Seats, temp => temp.sr.SeatId, s => s.SeatId, (temp, s) => new { temp.sr, temp.st, temp.m, s })
            .Select(x => new
            {
                x.sr.ReservationId,
                x.sr.SeatId,
                x.m.Price,
                x.m.MovieName,
                    x.s.SeatRow,
                x.s.SeatColumn
            })
            .ToList();

        if (!cart.Any() && !tickets.Any()) return RedirectToAction("ShoppingCart");

        // 2. Create parent SnackOrder
        if (person == null)
        {
            // Handle case where the person is not found
            return RedirectToAction("Error", new { message = "User not found in the system." });
        }


        var unpaidTicket = db.Tickets
                             .FirstOrDefault(sr => sr.PersonId == person.PersonId && sr.IsPayment == false);

        if (unpaidTicket == null)
        {
            string newTicketId = $"T{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
            unpaidTicket = new Ticket
            {
                TicketId = newTicketId,
                PersonId = person.PersonId,
                IsPayment = false
            };
            db.Tickets.Add(unpaidTicket);
            db.SaveChanges();
        }

        var snackOrder = new SnackOrder
        {
            TicketId = unpaidTicket.TicketId, // Set TicketId from the unpaid ticket
            Date = DateTime.Today.ToDateOnly(),
            Paid = false,
            MemberEmail = User.Identity!.Name!,
            Status = "not claimed",
            PersonId = person.PersonId
        };
        db.SnackOrders.Add(snackOrder);
        db.SaveChanges();

        // 3. Add items to SnackItems table
        foreach (var (snackId, quantity) in cart)
        {
            var snack = db.Snacks.Find(snackId);
            if (snack == null) continue;

            var totalPrice = snack.SnackPrice * quantity;

            var snackItem = new SnackItem
            {
                SnackOrderId = snackOrder.SnackOrderId,
                SnackId = snackId,
                Quantity = quantity,
                totalprice = totalPrice
            };

            db.SnackItems.Add(snackItem);
        }

        

        // 5. Prepare Stripe Session options
        var domain = "https://localhost:7023/";
        var options = new SessionCreateOptions
        {
            SuccessUrl = domain + "CheckOut/OrderConfirmation?sessionId={CHECKOUT_SESSION_ID}",
            CancelUrl = domain + "CheckOut/Failed",
            LineItems = new List<SessionLineItemOptions>(),
            Mode = "payment"
        };

        // Add snack items to Stripe session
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

        // Add ticket items to Stripe session
        foreach (var ticket in tickets)
        {
            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(ticket.Price * 100),
                    Currency = "myr",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = $"Ticket: {ticket.MovieName} Seats: (R- {ticket.SeatRow}, C- {ticket.SeatColumn})"
                    }
                },
                Quantity = 1
            });
        }

        // 6. Create Stripe Session
        var service = new SessionService();
        Session session = service.Create(options);

        // Store session ID in the SnackOrder
        snackOrder.StripeSessionId = session.Id;
        db.SaveChanges();

        // Clear shopping cart and redirect to Stripe payment page
        hp.SetCart(); // Clear snacks


        Response.Headers.Add("Location", session.Url);
        return new StatusCodeResult(303);
    }




    public IActionResult OrderConfirmation(string sessionId)
    {
        // 1. Get the person based on their email
        var person = db.Persons.FirstOrDefault(p => p.Email == User.Identity.Name);

        // 2. Check if the sessionId is invalid, clear cart and unpaid tickets
        if (string.IsNullOrEmpty(sessionId))
        {
            hp.SetCart(); // Clear snacks
            db.SeatReservations.RemoveRange(db.SeatReservations.Where(sr => sr.PersonId == person.PersonId && !sr.IsReservation)); // Clear tickets where IsReservation is false
            db.SaveChanges(); // Save changes
            return View("Failed");
        }

        // 3. Retrieve the Stripe session details
        var sessionService = new SessionService();
        Session session = sessionService.Get(sessionId);

        // 4. Check if the payment status is 'paid'
        if (session.PaymentStatus == "paid")
        {
            // 5. Retrieve the SnackOrder associated with the Stripe session
            var snackOrder = db.SnackOrders
                               .Include(o => o.SnackItems) // Include related SnackItems
                               .ThenInclude(i => i.Snack)  // Include related Snacks
                               .Include(o => o.Ticket)    // Include related Tickets
                               .SingleOrDefault(o => o.StripeSessionId == sessionId);

            if (snackOrder != null)
            {
                // 6. Mark the SnackOrder as paid
                snackOrder.Paid = true;

                // 7. Mark tickets as paid
                var tickets = db.Tickets
                            .Where(t => t.PersonId == snackOrder.PersonId && !t.IsPayment)
                            .ToList();
                foreach (var ticket in tickets)
                {
                    ticket.IsPayment = true; // Mark tickets as paid
                }

                // 8. Update Movie's NumOfPurchase based on the tickets purchased
                var ticketDetails = db.SeatReservations
                                      .Where(sr => sr.PersonId == person.PersonId)
                                      .Join(db.ShowTimes, sr => sr.ShowTimeId, st => st.ShowTimeId, (sr, st) => new { sr, st })
                                      .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.sr, temp.st, m })
                                      
                                      .Select(x => new
                                      {
                                          x.sr.ReservationId,
                                          x.sr.SeatId,
                                          x.m.Price,
                                          x.m.MovieName,
                                          x.m.MovieId // Include MovieId in the projection
                                      })
                                      .ToList();

                foreach (var ticket in ticketDetails)
                {
                    // Increment the number of purchases for each movie
                    var movie = db.Movies.SingleOrDefault(m => m.MovieId == ticket.MovieId);
                    if (movie != null)
                    {
                        movie.NumOfPurchase++; // Increment purchase count
                    }
                }

                // 9. Mark seat reservations as confirmed
                var seatReservations = db.SeatReservations
                                          .Where(sr => sr.PersonId == snackOrder.PersonId && !sr.IsReservation)
                                          .ToList();
                foreach (var reservation in seatReservations)
                {
                    reservation.IsReservation = true; // Confirm reservation
                }

                db.SaveChanges();

                // 10. Generate receipt and send it with QR code
                SendEReceiptWithQrCode(snackOrder);

                // 11. Redirect to the success page
                var snackIds = snackOrder.SnackItems.Select(i => i.SnackId).ToList();
                return RedirectToAction("Success", new { snackIds = string.Join(",", snackIds) });
            }
        }

        // 12. If payment was not successful, show the Failed view
        return View("Failed");
    }

    [HttpPost]
    public IActionResult ReCheckout(int orderId)
    {
        // Retrieve the specified unpaid snack order
        var order = db.SnackOrders.Include(o => o.SnackItems)
                                   .ThenInclude(ol => ol.Snack)
                                   .FirstOrDefault(o => o.SnackOrderId == orderId && !o.Paid);

     

        // Retrieve unpaid tickets associated with the person
        var tickets = db.SeatReservations
     .Where(sr => sr.PersonId == order.PersonId && sr.TicketId != null) // Ensure TicketId exists
     .Join(db.ShowTimes, sr => sr.ShowTimeId, st => st.ShowTimeId, (sr, st) => new { sr, st })
     .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.sr, temp.st, m })
     .Join(db.Seats, temp => temp.sr.SeatId, s => s.SeatId, (temp, s) => new { temp.sr, temp.st, temp.m, s })
     .Join(db.Tickets, temp => temp.sr.TicketId, t => t.TicketId, (temp, t) => new { temp, t })
     .Where(x => !x.t.IsPayment) // Include only unpaid tickets
     .Select(x => new
     {
         x.temp.sr.ReservationId,
         x.temp.m.Price,
         x.temp.m.MovieName,
         x.temp.s.SeatRow,
         x.temp.s.SeatColumn
     })
     .ToList();
        if (!tickets.Any() && !order.SnackItems.Any())
        {
            return RedirectToAction("ShoppingCart");
        }

        // Setup Stripe Session options
        var domain = "https://localhost:7023/";
        var options = new SessionCreateOptions
        {
            SuccessUrl = domain + "CheckOut/OrderConfirmation?sessionId={CHECKOUT_SESSION_ID}",
            CancelUrl = domain + "CheckOut/Failed",
            LineItems = new List<SessionLineItemOptions>(),
            Mode = "payment"
        };

        // Add snack items to Stripe session
        foreach (var orderLine in order.SnackItems)
        {
            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(orderLine.Snack.SnackPrice * 100),
                    Currency = "myr",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = orderLine.Snack.SnackName
                    }
                },
                Quantity = orderLine.Quantity
            });
        }

        // Add ticket items to Stripe session
        foreach (var ticket in tickets)
        {
            options.LineItems.Add(new SessionLineItemOptions
            {
                PriceData = new SessionLineItemPriceDataOptions
                {
                    UnitAmount = (long)(ticket.Price * 100),
                    Currency = "myr",
                    ProductData = new SessionLineItemPriceDataProductDataOptions
                    {
                        Name = $"Ticket: {ticket.MovieName} Seats: (R- {ticket.SeatRow}, C- {ticket.SeatColumn})"
                    }
                },
                Quantity = 1
            });
        }

        // Create Stripe Session
        var service = new SessionService();
        Session session = service.Create(options);

        // Store Stripe Session ID in the Snack Order
        order.StripeSessionId = session.Id;
        db.SaveChanges();

        // Redirect user to the Stripe-hosted payment page
        Response.Headers.Add("Location", session.Url);
        return new StatusCodeResult(303);
    }


    [HttpPost]
    public IActionResult DeleteSnackOrder(int orderId)
    {
        // Retrieve the snack order by ID, including related entities
        var snackOrder = db.SnackOrders
                           .Include(o => o.SnackItems)
                           .Include(o => o.Ticket) // Include Ticket to access TicketId
                           .FirstOrDefault(o => o.SnackOrderId == orderId);

        if (snackOrder == null)
        {
            return NotFound();
        }

        // Find related SeatReservations with IsReservation == false
        var seatReservationsToDelete = db.SeatReservations
                                         .Where(sr => sr.TicketId == snackOrder.TicketId && !sr.IsReservation)
                                         .ToList();

        if (seatReservationsToDelete.Any())
        {
            // Use a batch delete to remove all matching SeatReservations
            db.SeatReservations.RemoveRange(seatReservationsToDelete);
        }

        // Check if the ticket exists and IsPayment is false
        var ticketToDelete = snackOrder.Ticket;
        if (ticketToDelete != null && !ticketToDelete.IsPayment)
        {
            // Remove the ticket
            db.Tickets.Remove(ticketToDelete);
        }

        // Remove related SnackItems
        db.SnackItems.RemoveRange(snackOrder.SnackItems);

        // Remove the snack order
        db.SnackOrders.Remove(snackOrder);

        // Save changes
        db.SaveChanges();

        TempData["Info"] = "Order, associated seat reservations, and ticket deleted successfully.";
        return RedirectToAction("Order"); // Redirect to a list of orders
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
        if (snackOrder == null)
        {
            throw new ArgumentNullException(nameof(snackOrder), "Snack order cannot be null.");
        }

        // Fetch the user's email from the Users table
        var user = db.Persons.SingleOrDefault(u => u.Email == snackOrder.MemberEmail);

        // Null check for the user and email
        if (user == null || string.IsNullOrEmpty(user.Email))
        {
            throw new Exception("User or email not found for this order.");
        }

        // Prepare email content
        var emailVM = new EmailVM
        {
            Email = user.Email,
            Subject = $"E-Receipt with QR Code for Order #{snackOrder.SnackOrderId}",
            Body = GenerateEmailBody(snackOrder),
            IsBodyHtml = true
        };

        // Validate that the subject and body are not null
        if (string.IsNullOrEmpty(emailVM.Subject) || string.IsNullOrEmpty(emailVM.Body))
        {
            throw new Exception("Email subject or body is missing.");
        }

        // Construct email
        var mail = new MailMessage
        {
            Subject = emailVM.Subject,
            Body = emailVM.Body,
            IsBodyHtml = emailVM.IsBodyHtml
        };

        // Add recipient email address
        if (!string.IsNullOrEmpty(user.Name))
        {
            mail.To.Add(new MailAddress(emailVM.Email, user.Name));
        }
        else
        {
            mail.To.Add(new MailAddress(emailVM.Email, "Valued Customer"));
        }

        // Generate QR Code content
        if (snackOrder.SnackOrderId == 0 || snackOrder.Date == null)
        {
            throw new Exception("Invalid SnackOrder ID or Date.");
        }

        var qrContent = $"Order ID: {snackOrder.SnackOrderId}, Date: {snackOrder.Date:yyyy-MM-dd}";

        // Generate QR code bytes and ensure it is not null
        var qrCodeBytes = GenerateQrCodeBytes(qrContent);
        if (qrCodeBytes == null || qrCodeBytes.Length == 0)
        {
            throw new Exception("Failed to generate QR code.");
        }

        // Attach QR code as a file
        var qrAttachment = new Attachment(new MemoryStream(qrCodeBytes), "QRCode.png", MediaTypeNames.Image.Png);
        mail.Attachments.Add(qrAttachment);

        // Send email
        try
        {
            hp.SendEmail(mail);
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to send email: {ex.Message}", ex);
        }
    }


    private byte[] GenerateQrCodeBytes(string qrContent)
    {
        if (string.IsNullOrEmpty(qrContent))
        {
            throw new ArgumentException("QR content cannot be null or empty.", nameof(qrContent));
        }

        try
        {
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(qrContent, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(20); // Returns byte array
        }
        catch (Exception ex)
        {
            throw new Exception("Failed to generate QR code.", ex);
        }
    }


    private string GenerateEmailBody(SnackOrder snackOrder)
    {
        if (snackOrder == null)
        {
            throw new ArgumentNullException(nameof(snackOrder), "Snack order cannot be null.");
        }

        // Calculate total for the SnackItems in the order
        var snackItemsTotal = db.SnackItems
                                 .Where(item => item.SnackOrderId == snackOrder.SnackOrderId)
                                 .Sum(item => item.totalprice);

        // Retrieve the Ticket's TotalPrice
        var ticketTotal = db.Tickets
                            .Where(ticket => ticket.TicketId == snackOrder.TicketId)
                            .Select(ticket => ticket.TotalPrice)
                            .FirstOrDefault();

        // Final Total: SnackItems total + Ticket total
        var total = snackItemsTotal + ticketTotal;

        // Generate HTML email body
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
    <p>Your order <strong>#{snackOrder.SnackOrderId}</strong> has been successfully processed.</p>
    <p><strong>Order Details:</strong></p>
    <ul>
        <li>Order Date: {snackOrder.Date:yyyy-MM-dd}</li>
        <li>Snack Items Total: {snackItemsTotal:C}</li>
        <li>Ticket Total: {ticketTotal:C}</li>
        <li><strong>Grand Total: {total:C}</strong></li>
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
        var m = db.SnackOrders.Include(o => o.SnackItems).ThenInclude(ol => ol.Snack).Where(o => o.MemberEmail == User.Identity!.Name).OrderBy(o => o.SnackOrderId);

        return View(m);
    }

    public IActionResult OrderDetail(int id)
    {
        // Fetch the snack order, including related data
        var snackOrder = db.SnackOrders
            .Include(o => o.SnackItems)
            .ThenInclude(ol => ol.Snack)
            .FirstOrDefault(o => o.SnackOrderId == id && o.MemberEmail == User.Identity!.Name);

        if (snackOrder == null)
            return RedirectToAction("Order");

        // Fetch tickets associated with the snack order and ensure they are linked by SnackOrderId
        var tickets = db.SnackOrders
             .Where(so => so.SnackOrderId == id && so.MemberEmail == User.Identity!.Name) // Filter by SnackOrderId
             .Join(db.Tickets, so => so.TicketId, t => t.TicketId, (so, t) => new { so, t })
             .Join(db.SeatReservations, temp => temp.t.TicketId, sr => sr.TicketId, (temp, sr) => new { temp.so, temp.t, sr })
             .Join(db.ShowTimes, temp => temp.sr.ShowTimeId, st => st.ShowTimeId, (temp, st) => new { temp.so, temp.t, temp.sr, st })
             .Join(db.Movies, temp => temp.st.MovieId, m => m.MovieId, (temp, m) => new { temp.so, temp.t, temp.sr, temp.st, m })
             .Join(db.Halls, temp => temp.st.HallId, h => h.HallId, (temp, h) => new { temp.so, temp.t, temp.sr, temp.st, temp.m, h })
             .Join(db.Seats, temp => temp.sr.SeatId, s => s.SeatId, (temp, s) => new
             {
                 temp.t.TicketId,
                 temp.t.TicketPrice,
                 temp.t.TotalPrice,
                 temp.m.MovieName,
                 temp.m.MoviePoster,
                 temp.st.ShowDate,
                 temp.st.ShowTimeId,
                 HallName = temp.h.Name, // Hall Name
                 s.SeatRow, // Seat Row
                 s.SeatColumn // Seat Column
             })
             .GroupBy(x => new
             {
                 x.TicketId,
                 x.MovieName,
                 x.MoviePoster,
                 x.ShowDate,
                 x.HallName,
                 x.ShowTimeId,
                 x.TicketPrice,
                 x.TotalPrice
             })
             .Select(g => new TicketDetailViewModel
             {
                 TicketId = g.Key.TicketId,
                 MovieName = g.Key.MovieName,
                 MoviePhoto = g.Key.MoviePoster,
                 ShowDate = g.Key.ShowDate,
                 HallName = g.Key.HallName,
                 ShowTimeId = g.Key.ShowTimeId,
                 TicketPrice = g.Key.TicketPrice,
                 TotalPrice = g.Key.TotalPrice,
                 SeatRow = g.Select(x => x.SeatRow).ToList(), // Collect Seat Rows
                 SeatColumn = g.Select(x => x.SeatColumn).ToList() // Collect Seat Columns
             })
             .ToList();

        // Generate QR Code only if the order is paid
        if (snackOrder.Paid)
        {
            string qrCodeText = $"Order ID: {snackOrder.SnackOrderId}";
            byte[] qrCodeBytes = qRCodeGeneratorHelper.GenerateQRCode(qrCodeText);
            string qrCodeBase64 = $"data:image/png;base64,{Convert.ToBase64String(qrCodeBytes)}";

            // Pass the QR Code URL to the view
            ViewBag.QRCodeImageUrl = qrCodeBase64;
        }

        // Prepare the view model
        var model = new SnackOrderViewModel
        {
            SnackOrder = snackOrder, // Assign the snack order
            Tickets = tickets // Assign the tickets list
        };

        return View(model);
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

    private int GetCurrentPersonId()
    {
        var personId = HttpContext.Session.GetInt32("PersonId");
        if (personId.HasValue)
        {
            return personId.Value;
        }

        // If session does not contain PersonId, handle the case (e.g., redirect to login)
        throw new InvalidOperationException("PersonId is not available. Please log in again.");
    }


}
