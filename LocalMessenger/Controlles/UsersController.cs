using Microsoft.AspNetCore.Mvc;
using LocalMessenger.Models;
using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.Data.Common;

public class UsersController : Controller
{
    private static List<User> users = new();

    public IActionResult Index()
    {
        return View(users);
    }

    [HttpPost]
    public IActionResult Send( string Name, string Surname, int UserID, DateTime Birthday, DateTime Age )
    {
        if (!string.IsNullOrEmpty(Name))
            users.Add(new User {
                UserID = users.Count + 1,
                Name = Name,
                Birthday = Birthday
                Age= 
            });

        return RedirectToAction("Index");
    }
}