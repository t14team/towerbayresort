using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TowerBayResort.Models;

namespace TowerBayResort.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly SiteSettings _site;

    public HomeController(ILogger<HomeController> logger, IOptions<SiteSettings> siteOptions)
    {
        _logger = logger;
        _site = siteOptions.Value;
    }

    public async Task<IActionResult> Index(string? gclid, string? gbraid)
    {
        var hotels = new List<HotelCard>
        {
            new HotelCard
            {
                Name = "Grand Tower Palace & Casino",
                Location = "Monaco, French Riviera",
                Description = "Rising above the legendary Monaco harbour, this iconic gold-clad tower fuses Baroque grandeur with a world-class casino floor, private sky suites, and panoramic infinity pools overlooking the Mediterranean.",
                ImageUrl = "/images/resort-1.jpg",
                Amenities = new[] { "Casino Floor", "Sky Suites", "Rooftop Pool", "Gold Spa", "Michelin Dining" }
            },
            new HotelCard
            {
                Name = "Royal Crown Grand Estate",
                Location = "Las Vegas, Nevada",
                Description = "A vertical monument to gold-standard luxury on the Strip — featuring an imperial gaming lounge, rare champagne cellar, VIP penthouse suites, and nightly headline entertainment under glittering chandeliers.",
                ImageUrl = "/images/resort-2.jpg",
                Amenities = new[] { "VIP Gaming", "Penthouse Suites", "Champagne Cellar", "Live Shows", "Fine Dining" }
            },
            new HotelCard
            {
                Name = "Imperial Spire Resort",
                Location = "Macau, SAR China",
                Description = "Macau's most prestigious tower destination — a statement in classical gold luxury with its soaring atrium lobby, exclusive baccarat rooms, rooftop terrace, and award-winning Cantonese fine dining.",
                ImageUrl = "/images/resort-3.jpg",
                Amenities = new[] { "Baccarat Rooms", "Atrium Lobby", "Rooftop Terrace", "Gold Suite", "Cantonese Cuisine" }
            },
            new HotelCard
            {
                Name = "Golden Spire Marina Hotel",
                Location = "Dubai Marina, UAE",
                Description = "A gleaming tower of gold-tinted glass overlooking Dubai Marina — offering an opulent casino lounge, private yacht access, infinity edge pool, and the city's most sought-after sunset terrace.",
                ImageUrl = "/images/resort-4.jpg",
                Amenities = new[] { "Marina Views", "Casino Lounge", "Yacht Access", "Infinity Pool", "VIP Concierge" }
            }
        };

        return View(hotels);
    }

    public IActionResult About() => View();

    public IActionResult Privacy() => View();

    public IActionResult Terms() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        _logger.LogInformation("Contact form submitted by {Name} <{Email}> — Subject: {Subject}", model.Name, model.Email, model.Subject);
        TempData["Success"] = "true";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }
}
