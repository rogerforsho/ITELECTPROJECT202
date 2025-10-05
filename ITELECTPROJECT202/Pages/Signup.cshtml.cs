using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using System.ComponentModel.DataAnnotations;

namespace ITELECTPROJECT202.Pages
{
    [AllowAnonymous]
    public class SignupModel : PageModel
    {
        [BindProperty]
        public SignupFormModel SignupForm { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }
        public bool IsSubmitted { get; set; }
        public string? Message { get; set; }

        private const string ConnectionString = "Server=localhost;Database=users_db;User=root;Password=;";

        public void OnGet()
        {
            // Initialize the page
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

                // Check if email already exists
                var checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                using (var checkCommand = new MySqlCommand(checkQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@Email", SignupForm.Email);
                    var count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    if (count > 0)
                    {
                        ModelState.AddModelError(string.Empty, "An account with this email already exists.");
                        return Page();
                    }
                }

                // Insert new user
                var insertQuery = "INSERT INTO Users (Email, Password) VALUES (@Email, @Password)";
                using (var insertCommand = new MySqlCommand(insertQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@Email", SignupForm.Email);
                    // In a production environment, hash the password before storing
                    insertCommand.Parameters.AddWithValue("@Password", SignupForm.Password);
                    await insertCommand.ExecuteNonQueryAsync();
                }

                IsSubmitted = true;
                Message = "Registration successful! You can now log in.";
                return Page();
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while processing your request. Please try again later.");
                return Page();
            }
        }
    }

    public class SignupFormModel
    {
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email address.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least {2} characters long.")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Confirm Password is required.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
        public string ConfirmPassword { get; set; } = "";
    }
}
