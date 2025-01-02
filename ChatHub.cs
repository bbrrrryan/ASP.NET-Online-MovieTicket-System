using Microsoft.AspNetCore.SignalR;

namespace Demo
{
    public class ChatHub : Hub
    {
        private static readonly Dictionary<string, string> faq = new Dictionary<string, string>
        {
            { "payment", "We accept credit cards, debit cards, PayPal, and gift cards for payment." },
            { "book", "You can book a ticket by selecting a movie, choosing a showtime, and proceeding with the payment." },
            { "now showing", "You can view a list of movies currently playing on our 'Now Showing' page." },
            { "book tickets online", "Yes, you can book tickets online through our website or mobile app." },
            { "cancel ticket", "You can cancel your ticket through the 'My Bookings' section, provided it is at least 24 hours before the showtime." },
            { "refund", "Tickets are refundable if canceled at least 24 hours before the showtime." },
            { "check", "You can check your booking details by visiting the 'User Dashbord' page on our website." },
            { "student discount", "Yes, we offer a 10% discount for students with a valid student ID." },
            { "3D movies", "Yes, we offer 3D movie showings for select titles. You can filter for 3D movies when booking tickets." },
            { "category", "We offer a variety of movie category including Action, Comedy, Drama, Horror, Animation, and Romance." },
            { "seating", "You can choose your preferred seat from available options during the booking process." },
            { "gift cards", "We accept gift cards for payment. You can purchase them online or at our cinema locations." },
            { "showtimes", "Showtimes are available on our website and app, and they are updated regularly for all movies." },
            { "movie details", "For detailed information about a movie, including cast, plot, and duration, visit the movie's page on our site." },
            { "membership", "We offer a membership program that provides discounts on tickets, exclusive offers, and priority booking." },
            { "contact support", "You can contact our support team by visiting the 'Contact Us' page on our website, where you'll find chat support, email, and phone numbers." },
            { "gift card balance", "To check your gift card balance, visit the 'Gift Card' section of our website or app." },
            { "theater location", "You can find the locations of our theaters on the 'Theaters' page on our website." },
            { "movie rating", "Movie ratings are available on each movie's page. They are provided by both critics and users." },
            { "VIP tickets", "We offer VIP tickets that include extra amenities such as priority seating, special lounge access, and complimentary drinks." },
            { "group booking", "For group bookings, you can contact our support team or use the group booking option on the website to get a discount for large groups." },
            { "working hours", "Our theaters are open from 10:00 AM to 11:00 PM daily." }
        };

        public async Task SendMessage(string message)
        {
            string response = GetAnswer(message);
            await Clients.Caller.SendAsync("ReceiveMessage", "Admin", response);
        }

        private string GetAnswer(string message)
        {
            // Normalize the message to lower case for case-insensitive matching
            string lowerMessage = message.ToLower();

            // Search for matching keywords and return corresponding response
            foreach (var keyword in faq.Keys)
            {
                if (lowerMessage.Contains(keyword))
                {
                    return faq[keyword];
                }
            }

            // Default fallback message if no match is found
            return "Sorry, I didn't understand that. Can you try rephrasing your question?";
        }
    }
}
