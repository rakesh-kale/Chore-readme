using ePizzaHub.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ePizzaHub.WebUI.Controllers
{
    public class BaseController : Controller
    {
        // accessing current user with the hel of _userManager
        protected UserManager<User> _userManager;
        public User CurrentUser
        {
            get
            {
                if (User.Identity.Name != null)
                    return _userManager.FindByNameAsync(User.Identity.Name).Result;
                else
                    return null;
            }
         }
        public BaseController(UserManager<User> userManager)
        {
            _userManager = userManager; // constructor injection
        }
    }
}
