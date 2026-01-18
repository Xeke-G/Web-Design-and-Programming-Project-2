using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WDP2022A2Win.Models;
using WDP2022A2Win.Data;



namespace WDP2022A2Win.Controllers
{
    public class HomeController : Controller
    {
        

        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var allDiscussions = from result in _context.Company
                                 orderby result.Like descending
                                 select result;

            return View(await allDiscussions.ToListAsync());

            //return View(await _context.Company.ToListAsync());
        }

        public async Task<IActionResult> Companies()
        {
            if (!User.Identity.IsAuthenticated)
            {
                foreach (var post in _context.Company)
                {
                    post.canIncreaseLike = true;
                }
                await _context.SaveChangesAsync();
            }


            var allDiscussions = from result in _context.Company
                                 orderby result.Like descending
                                 select result;

            return View(await allDiscussions.ToListAsync());

            //return View(await _context.Company.ToListAsync());
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}