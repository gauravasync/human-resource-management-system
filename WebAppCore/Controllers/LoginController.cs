using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAppCore.Data;
using WebAppCore.Models;

namespace WebAppCore.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly DataAccessLayer _dataAccess;

        public LoginController(DataAccessLayer dataAccess)
        {
            _dataAccess = dataAccess;
        }

        [HttpGet]
        public IActionResult Login()
        
        {
            return View(); 
        }

        [HttpPost]
        [ActionName("LoginPost")]
        public IActionResult LoginPost(Login model)
        {
            //if (!ModelState.IsValid)
            //    return View(model);

            var user = _dataAccess.LoginUser(model);

            if (user != null)
            {
                // Set session
                HttpContext.Session.SetInt32("USERID", user.USERID);
                HttpContext.Session.SetString("EMP_NAME", user.EMP_NAME ?? "");
                HttpContext.Session.SetString("EMP_CODE", user.EMP_CODE ?? "");
                HttpContext.Session.SetInt32("PLANTID", user.PLANTID);
                HttpContext.Session.SetString("ProfilePhoto", user.ProfilePhoto ?? "");
                HttpContext.Session.SetInt32("ROLEID", user.Role);

                return RedirectToAction("Index", "Home");
            }

            TempData["ErrorMessage"] = "Invalid username or password.";
            return RedirectToAction("Login", "Login");
             
        }


        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Login");
        }
    }
}
