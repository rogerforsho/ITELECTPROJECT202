using ITELECTPROJECT202.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.Security.Claims;

namespace ITELECTPROJECT202.Pages
{
    [AllowAnonymous] // login page should be accessible without auth
    public class LoginModel : PageModel
    {
        [BindProperty]
        public LoginFormModel LoginForm { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        private const string ConnectionString = "Server=localhost;Database=users_db;user=root;Password=;";

        public void OnGet()
        {
            // nothing special on GET
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                using var connection = new MySqlConnection(ConnectionString);
                await connection.OpenAsync();

                var query = "SELECT COUNT(*) FROM users WHERE Email = @Email AND Password = @Password";
                using var command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@Email", LoginForm.Email);
                command.Parameters.AddWithValue("@Password", LoginForm.Password);

                var result = Convert.ToInt32(await command.ExecuteScalarAsync());

                if (result > 0)
                {
                    // ? Step 4: Create claims for authentication
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, LoginForm.Email) // store user email
                    };

                    var identity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var principal = new ClaimsPrincipal(identity);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = false, // keeps login even after browser is closed
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30) // cookie lifetime
                    };

                    // ? Sign in with cookies
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        principal,
                        authProperties);

                    // ? Redirect to home
                    return RedirectToPage("/Index");
                }

                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your request. Please try again later.");
                return Page();
            }
        }
    }
}
