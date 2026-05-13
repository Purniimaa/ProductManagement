using FirstMVC.Data;
using FirstMVC.DTOs;
using FirstMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FirstMVC.Controllers
{
    public class AuthController(AppDbContext _context) : Controller //mvc for api it is contollerbase
    {
        //private readonly AppDbContext _context;

        //public AuthController(AppDbContext context )
        //{
        //    _context = context;
        //}
        public IActionResult Login()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            return View();
        }

        public IActionResult Register()
        {
            return View();
        }

        public async Task<IActionResult> CreateUser(Userdto dto)
        {
            if(dto ==null  || string.IsNullOrEmpty(dto.Username) || string.IsNullOrEmpty(dto.Password) || string.IsNullOrEmpty(dto.Email))
            {
                ViewBag.ErrorMessage = "Please fill all field";
                return View("Register");
            }
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);
            if (existingUser == null)
            {
                var user = new User
                {
                    Username = dto.Username,
                    Email = dto.Email,
                    Password = dto.Password
                };
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
            }
            else
            {
                ViewBag.ErrorMessage = "User with same email already exist"; // controller-> view
                return View("Register");
            }
            TempData["SuccessMessage"] = "User created successfully . Please log in";
            return RedirectToAction("Login");



        }

        public async Task<IActionResult> LoginUser(Userdto dto)
        {
            var isUserExists = await _context.Users.FirstOrDefaultAsync(x => x.Email == dto.Email);


            if (isUserExists == null)
            {
                ViewBag.ErrorMessage = "User with this email already exists";
                return View("Login");
            }
            if(isUserExists.Password == dto.Password && isUserExists.Email == dto.Email)
            {
                var token = GenerateJwtToken(dto);

                Response.Cookies.Append("jwt_key",token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddMinutes(30)
                });
                return RedirectToAction("Index","Dashboard");
            }
            else
            {
                ViewBag.ErrorMessage = "Incorrect Password";
                return View("Login");
            }
        }



        private string GenerateJwtToken(Userdto user)
        {
            var jwtHandler = new JwtSecurityTokenHandler();

            var key = Encoding.UTF8.GetBytes(
                "9ef9198b49ac5dfa6796bcb304d0fdef04711f6f0de8e0da6d4b1b034c6d18b7");

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.Username ?? ""),
        new Claim(ClaimTypes.Email, user.Email ?? "")
    };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),

                Expires = DateTime.UtcNow.AddMinutes(30),

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = jwtHandler.CreateToken(tokenDescriptor);

            return jwtHandler.WriteToken(token);
        }

        public IActionResult LogoutUser()
        {
            Response.Cookies.Delete("jwt_key");
            return RedirectToAction("Login");
        }
    }
}
