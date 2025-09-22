using System.Security.Claims;
using Linkup.application.Interfaces.Services;
using Linkup.infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Linkup.web.Controllers;


public class AuthController:Controller
{
    private readonly IAuthService _authService;
    private readonly AppDbContext _dbContext;
    private readonly IUserService _userService;

    public AuthController(IAuthService authService,AppDbContext context,IUserService userService)
    {
        _authService = authService;
        _dbContext = context;
        _userService = userService;
    }
    
    public IActionResult Index()
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index","Home");
        }
        return View();
    }

    
    [HttpGet("signup")]
    public IActionResult Signup()
    {
        if (User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index","Home");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login()
    {
        var formCollection = Request.Form;
        var email = formCollection["email"].ToString();
        var password = formCollection["password"].ToString();

     


        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            TempData["ErrorMessage"] = "Email or password is empty";
            return RedirectToAction("Index");
        }
        
        var existingUser = await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (existingUser==null)
        {
            TempData["ErrorMessage"] = "This email is not registered. Please sign up instead.";
            return RedirectToAction("Index");
        }

        if (!existingUser.IsEmailVerified)
        {
            TempData["ErrorMessage"] = "Please verify your email before logging in.";
            return RedirectToAction("Index");
        }

        bool isPasswordCorrect=_authService.VerifyPassword(password,existingUser.Password);
        if (!isPasswordCorrect)
        {
            TempData["ErrorMessage"] = "Incorrect password";
            return RedirectToAction("Index");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString()),
            new Claim(ClaimTypes.Name, existingUser.Fullname),
            new Claim(ClaimTypes.Email,existingUser.Email),
            new Claim(ClaimTypes.Role,existingUser.Role)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,principal);
        return RedirectToAction("Index","Home");
    }

    [HttpPost]
    public async Task<IActionResult> Register()
    {
        var formCollection = Request.Form;
        var fullname = formCollection["fullname"].ToString();
        var email = formCollection["email"].ToString();
        var password = formCollection["password"].ToString();

        if (string.IsNullOrWhiteSpace(fullname
            ) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            TempData["ErrorMessage"] = "fullname or email or password is empty";
            return RedirectToAction("Signup");
        }
        
        bool isUserAlreadyExist = await _dbContext.Users.AnyAsync(u => u.Email == email);
        if (isUserAlreadyExist)
        { 
            TempData["ErrorMessage"] = "This email is already registered. Please log in instead.";
            return RedirectToAction("Signup");
        }
        
        string hashedPassword=_authService.PasswordHash(password);
        
        await _userService.Add(fullname,email,hashedPassword);
        
        TempData["SuccessMessage"] = "A verification link has been sent to your email. Please check your inbox/spam.";
        return RedirectToAction("Index");
    }


    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["SuccessMessage"] = "You have successfully logged out!";
        return RedirectToAction("Index", "Auth");
    }

    public async Task<IActionResult> Verify(string token)
    {
        var verificationToken = await _dbContext.VerificationTokens.Include(vt=>vt.User).FirstOrDefaultAsync(t => t.TokenId.ToString() == token);
        if(verificationToken==null) 
        {
           return Content("Invalid token");
        }
        await _authService.VerifyToken(verificationToken);

        TempData["SuccessMessage"] = "Your email has been verified successfully!";
        return RedirectToAction("Index");

    }

}