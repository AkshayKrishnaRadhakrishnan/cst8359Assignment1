using Assignment1_EventSignup.Models;
using Microsoft.AspNetCore.Identity;

namespace Assignment1_EventSignup.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(AppDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            context.Database.EnsureCreated();

            // Seed roles
            if (!await roleManager.RoleExistsAsync("Organizer"))
                await roleManager.CreateAsync(new IdentityRole("Organizer"));

            if (!await roleManager.RoleExistsAsync("Attendee"))
                await roleManager.CreateAsync(new IdentityRole("Attendee"));

            // Seed organizer user
            var organizer = await userManager.FindByEmailAsync("organizer@test.com");
            if (organizer == null)
            {
                organizer = new IdentityUser
                {
                    UserName = "organizer@test.com",
                    Email = "organizer@test.com",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(organizer, "Organizer123!");
                await userManager.AddToRoleAsync(organizer, "Organizer");
            }

            // Seed attendee user
            var attendee = await userManager.FindByEmailAsync("attendee@test.com");
            if (attendee == null)
            {
                attendee = new IdentityUser
                {
                    UserName = "attendee@test.com",
                    Email = "attendee@test.com",
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(attendee, "Attendee123!");
                await userManager.AddToRoleAsync(attendee, "Attendee");
            }

            // Seed events
            if (!context.Events.Any())
            {
                var events = new List<Event>
                {
                    new Event
                    {
                        Title = "Routing Workshop",
                        Description = "A hands-on workshop covering ASP.NET Core routing.",
                        Date = new DateTime(2026, 3, 17),
                        Location = "Algonquin College - T Building",
                        BannerUrl = "",
                        OrganizerUserId = organizer.Id,
                        Attendees = new List<Attendee>()
                    },
                    new Event
                    {
                        Title = "Tech Conference 2026",
                        Description = "A full-day conference about cloud, AI, and enterprise apps.",
                        Date = new DateTime(2026, 3, 27),
                        Location = "Ottawa Convention Centre",
                        BannerUrl = "",
                        OrganizerUserId = organizer.Id,
                        Attendees = new List<Attendee>()
                    },
                    new Event
                    {
                        Title = "EF Core Bootcamp",
                        Description = "Deep dive into Entity Framework Core.",
                        Date = new DateTime(2026, 4, 6),
                        Location = "Online",
                        BannerUrl = "",
                        OrganizerUserId = organizer.Id,
                        Attendees = new List<Attendee>()
                    }
                };

                context.Events.AddRange(events);
                await context.SaveChangesAsync();
            }
        }
    }
}