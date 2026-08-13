using Assignment1_EventSignup.Data;
using Assignment1_EventSignup.Hubs;
using Assignment1_EventSignup.Models;
using Assignment1_EventSignup.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Assignment1_EventSignup.Controllers
{
    [Route("events")]
    public class EventController : Controller
    {
        private readonly AppDbContext _context;
        private readonly BlobService _blobService;
        private readonly IHubContext<EventHub> _hubContext;
        private readonly UserManager<IdentityUser> _userManager;

        public EventController(AppDbContext context, BlobService blobService, IHubContext<EventHub> hubContext, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _blobService = blobService;
            _hubContext = hubContext;
            _userManager = userManager;
        }

        // GET: /events
        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var events = await _context.Events.Include(e => e.Attendees).ToListAsync();
            return View(events);
        }

        // GET: /events/details/1
        [HttpGet("details/{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            // Check if current user is already registered
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["AlreadyRegistered"] = ev.Attendees.Any(a => a.UserId == userId);
            ViewData["OrganizerUserId"] = ev.OrganizerUserId;

            return View(ev);
        }

        // GET: /events/create
        [HttpGet("create")]
        [Authorize(Roles = "Organizer")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /events/create
        [HttpPost("create")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Create(Event ev, IFormFile? bannerImage)
        {
            if (ModelState.IsValid)
            {
                if (bannerImage != null && bannerImage.Length > 0)
                    ev.BannerUrl = await _blobService.UploadImageAsync(bannerImage);

                ev.OrganizerUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
                _context.Events.Add(ev);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ev);
        }

        // GET: /events/edit/1
        [HttpGet("edit/{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Edit(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /events/edit/1
        [HttpPost("edit/{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Edit(int id, Event ev, IFormFile? bannerImage)
        {
            if (id != ev.Id) return NotFound();

            if (ModelState.IsValid)
            {
                if (bannerImage != null && bannerImage.Length > 0)
                    ev.BannerUrl = await _blobService.UploadImageAsync(bannerImage);

                _context.Update(ev);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(ev);
        }

        // GET: /events/delete/1
        [HttpGet("delete/{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> Delete(int id)
        {
            var ev = await _context.Events.Include(e => e.Attendees).FirstOrDefaultAsync(e => e.Id == id);
            if (ev == null) return NotFound();
            return View(ev);
        }

        // POST: /events/delete/1
        [HttpPost("delete/{id}")]
        [Authorize(Roles = "Organizer")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ev = await _context.Events.FindAsync(id);
            if (ev != null)
            {
                _context.Events.Remove(ev);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        // POST: /events/register/1 — self registration
        [HttpPost("register/{id}")]
        [Authorize]
        public async Task<IActionResult> Register(int id)
        {
            var ev = await _context.Events
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (ev == null) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var user = await _userManager.FindByIdAsync(userId);

            // Prevent duplicate registration
            if (ev.Attendees.Any(a => a.UserId == userId))
            {
                TempData["Error"] = "You are already registered for this event.";
                return RedirectToAction("Details", new { id });
            }

            var attendee = new Attendee
            {
                Id = Guid.NewGuid().ToString(),
                Name = user!.UserName!,
                Email = user.Email!,
                EventId = id,
                UserId = userId
            };

            _context.Attendees.Add(attendee);
            await _context.SaveChangesAsync();

            // SignalR — broadcast to all users viewing this event
            var attendeeCount = ev.Attendees.Count + 1;
            await _hubContext.Clients.Group($"event-{id}")
                .SendAsync("AttendeeRegistered", attendee.Name, attendeeCount);

            // SignalR — private notification to organizer
            if (!string.IsNullOrEmpty(ev.OrganizerUserId))
            {
                await _hubContext.Clients.User(ev.OrganizerUserId)
                    .SendAsync("OrganizerNotification", $"{attendee.Email} just registered for your {ev.Title}.");
            }

            return RedirectToAction("Details", new { id });
        }

        // POST: /events/unregister/1 — self unregister
        [HttpPost("unregister/{id}")]
        [Authorize]
        public async Task<IActionResult> Unregister(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var attendee = await _context.Attendees
                .FirstOrDefaultAsync(a => a.EventId == id && a.UserId == userId);

            if (attendee != null)
            {
                _context.Attendees.Remove(attendee);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Details", new { id });
        }
    }
}