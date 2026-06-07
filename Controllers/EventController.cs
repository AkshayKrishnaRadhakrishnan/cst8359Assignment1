using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1_EventSignup.Controllers
{
    public class EventController : Controller
    {
        // Static list simulates database persistence across requests
        private static List<Event> _events = new List<Event>
        {
            new Event
            {
                Id = 1,
                Title = "Career Fair",
                Date = new DateTime(2026, 2, 1),
                Location = "Gym",
                Attendees = new List<Attendee>()
            },
            new Event
            {
                Id = 2,
                Title = "Tech Talk",
                Date = new DateTime(2026, 2, 8),
                Location = "Auditorium",
                Attendees = new List<Attendee>()
            },
            new Event
            {
                Id = 3,
                Title = "Hack Night",
                Date = new DateTime(2026, 2, 15),
                Location = "Library",
                Attendees = new List<Attendee>()
            }
        };


        // Displays all events
        public IActionResult Index()
        {
            ViewData["Title"] = "Event Manager";
            return View(_events);
        }


        // Displays attendees and signup form for a specific event
        public IActionResult ManageAttendees(int id)
        {
            // Find event using LINQ FirstOrDefault as required
            var eventItem = _events.FirstOrDefault(e => e.Id == id);

            if (eventItem == null)
            {
                return NotFound();
            }

            ViewData["Title"] = $"Manage Attendees – {eventItem.Title}";
            return View(eventItem);
        }


        // Handles the signup form submission
        [HttpPost]
        public IActionResult SignUp(int id, string name, string email)
        {
            var eventItem = _events.FirstOrDefault(e => e.Id == id);

            if (eventItem != null && !string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(email))
            {
                eventItem.Attendees.Add(new Attendee
                {
                    Name = name,
                    Email = email
                });

                ViewData["SuccessMessage"] = "Attendee registered!";
            }

            ViewData["Title"] = $"Manage Attendees – {eventItem?.Title}";
            return View("ManageAttendees", eventItem);
        }
    }
}