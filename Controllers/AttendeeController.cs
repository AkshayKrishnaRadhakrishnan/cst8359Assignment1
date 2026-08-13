using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Assignment1_EventSignup.Controllers
{
    [Route("events/{eventId}/attendees")]
    [Authorize(Roles = "Organizer")]
    public class AttendeeController : Controller
    {
        private readonly AppDbContext _context;

        public AttendeeController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(int eventId)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (ev == null) return NotFound();

            ViewData["EventId"] = eventId;
            ViewData["EventTitle"] = ev.Title;
            return View(ev.Attendees);
        }

        [HttpGet("create")]
        public async Task<IActionResult> Create(int eventId)
        {
            var ev = await _context.Events.FindAsync(eventId);
            if (ev == null) return NotFound();

            ViewData["EventId"] = eventId;
            ViewData["EventTitle"] = ev.Title;
            return View();
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(int eventId, Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                attendee.EventId = eventId;
                attendee.Id = Guid.NewGuid().ToString();
                _context.Attendees.Add(attendee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", new { eventId });
            }

            ViewData["EventId"] = eventId;
            return View(attendee);
        }

        [HttpGet("edit/{id}")]
        public async Task<IActionResult> Edit(int eventId, string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null) return NotFound();

            ViewData["EventId"] = eventId;
            return View(attendee);
        }

        [HttpPost("edit/{id}")]
        public async Task<IActionResult> Edit(int eventId, string id, Attendee attendee)
        {
            if (ModelState.IsValid)
            {
                attendee.EventId = eventId;
                _context.Update(attendee);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", new { eventId });
            }

            ViewData["EventId"] = eventId;
            return View(attendee);
        }

        [HttpGet("delete/{id}")]
        public async Task<IActionResult> Delete(int eventId, string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee == null) return NotFound();

            ViewData["EventId"] = eventId;
            return View(attendee);
        }

        [HttpPost("delete/{id}")]
        public async Task<IActionResult> DeleteConfirmed(int eventId, string id)
        {
            var attendee = await _context.Attendees.FindAsync(id);
            if (attendee != null)
            {
                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", new { eventId });
        }
    }
}