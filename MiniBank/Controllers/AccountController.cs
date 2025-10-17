using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MiniBank.Models;
namespace MiniBank.Controllers
{
    public class AccountController : Controller
    {
       
        // GET: Login
    MiniBankEntities db=new MiniBankEntities();
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Username, string Password )
        { var user=db.UserRegisters.FirstOrDefault(x => x.Username == Username&& x.Password==Password);
            if (user != null)
            {
                Session["UserID"]=user.UserID;
                Session["Role"] = user.Role;
                Session["UserName"]=user.Username;

                if(user.Role == "Manager")
                {
                    return RedirectToAction("Index", "Manager");

                }
                else if(user.Role == "Employee")
                {
                    return RedirectToAction("Index", "Employee");
                }
                else
                {
                    return RedirectToAction("Index", "Customer");
                }
            }
            ViewBag.Error = "Invaid credentials!";
            return View();
        }


        public ActionResult SignUp()
        {
           return View();
        }
        [HttpPost]
        public ActionResult SignUp(UserRegister u)
        {
            if (ModelState.IsValid)
            {
                db.UserRegisters.Add(u);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View(u);
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }

    }
}