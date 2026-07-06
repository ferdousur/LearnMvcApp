using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LearnMvcApp.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

namespace LearnMvcApp.Controllers;


public class HomeController : Controller
{

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
    [HttpGet]
    public IActionResult Feedback()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Feedback(string message)
    {
        ViewBag.SubmittedMessage = message;
        return View();
    }

    [HttpGet]
    public IActionResult GetTime()
    {
        return Json(new { currentTime = DateTime.Now.ToString("hh:mm:ss tt") });
    }
    [HttpPost]

    [ValidateAntiForgeryToken]
    public IActionResult SubmitFeedbackAjax(string message)
    {
        return Json(new { success = true, receivedMessage = message });
    }


    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        if (username == "admin" && password == "1234")
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return RedirectToAction("Index");
        }

        ViewBag.Error = "Invalid username or password";
        return View();
    }

}
