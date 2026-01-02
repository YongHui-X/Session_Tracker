using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Sessions_WS.Models;

namespace Sessions_WS.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public IActionResult Login()
    {
        ISession sessionObj = HttpContext.Session;
        
        string? usernameInSession = sessionObj.GetString("username");
        
        if (usernameInSession != null)
            return RedirectToAction("Track");
        
        return View();
    }

    [HttpPost]
    public IActionResult Login(string username)
    {
        ISession sessionObj = HttpContext.Session;
        

        if (String.IsNullOrEmpty(username))
        {
            ViewData["error"] = "Username is required";
            return View("Login"); //view is to stay on same page
        }
        //setString
        sessionObj.SetString("username", username);
        
        return RedirectToAction("Track", "Home"); //no need specifcy controller name if same controller
    }
    
    public IActionResult Track(string clickedBtn)
    {
        ISession sessionObj = HttpContext.Session;
        
        string? usernameInSession = sessionObj.GetString("username");

        //if username doesnt exist, redirect
        if (usernameInSession == null)
        {
            return RedirectToAction("Login");
        }
        
        //Get existing history from session (if it's the first click, use empty string)
        string history = sessionObj.GetString("history") ?? ""; 
        
        //If a button was clicked, add it to the history string
        if (!string.IsNullOrEmpty(clickedBtn))
        {
            history += clickedBtn + " "; // Add the number and a space
            
            //Save the updated string back to the session
            sessionObj.SetString("history", history);
        }

        //pass to view to display username and history
        ViewData["username"] = usernameInSession;
        ViewData["history"] = history;
        
        return View();
    }

    public IActionResult Logout()
    {
        ISession sessionObj = HttpContext.Session;
        
        sessionObj.Clear(); //sessionObj.Remove() to remove specifics. clear for all
        return RedirectToAction("Login");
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
}