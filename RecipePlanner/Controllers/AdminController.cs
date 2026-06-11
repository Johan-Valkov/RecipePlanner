using Microsoft.AspNetCore.Mvc;
using RecipePlanner.Helpers;

namespace RecipePlanner.Controllers
{
    public class AdminController : Controller
    {
        // GET: /Admin/Login
        public IActionResult Login(string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string password, string? returnUrl)
        {
            if (password == AdminAuth.Password)
            {
                HttpContext.Session.SetString(AdminAuth.SessionKey, "1");
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    return Redirect(returnUrl);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Грешна парола";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // GET: /Admin/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Remove(AdminAuth.SessionKey);
            return RedirectToAction("Index", "Home");
        }
    }
}