using ITELECTPROJECT202.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;

namespace ITELECTPROJECT202.Pages
{
    /// <summary>
    /// PageModel for handling feedback form submissions.
    /// This class manages direct database operations with MySQL for storing feedback.
    /// </summary>
    public class FeedbackModel : PageModel
    {
        /// <summary>
        /// Gets or sets the feedback form data model.
        /// This property is bound to the form data in the page.
        /// </summary>
        [BindProperty]
        public FeedbackFormModel FeedbackForm { get; set; } = new FeedbackFormModel();

        /// <summary>
        /// Gets or sets the message to display to the user.
        /// Used for success/error notifications.
        /// </summary>
        public string? Message { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the form was submitted.
        /// Used to control the display of success/error messages.
        /// </summary>
        public bool IsSubmitted { get; set; }

        /// <summary>
        /// Handles GET requests to initialize the feedback form.
        /// </summary>
        public void OnGet()
        {
            FeedbackForm = new FeedbackFormModel();
            IsSubmitted = false;
            Message = null;
        }

        /// <summary>
        /// Handles POST requests to submit feedback to the database.
        /// Uses direct MySQL connection to store feedback data.
        /// </summary>
        /// <returns>The page result after processing the submission.</returns>
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                IsSubmitted = false;
                return Page();
            }

            try
            {
                // Database connection configuration (updated port to 3306)
                string connStr = "server=localhost;user=root;database=feedback_db;port=3306;password=";
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    await conn.OpenAsync();

                    // SQL query with parameterized values for security
                    string sql = "INSERT INTO feedbackforms (email, address, department, concern) VALUES (@email, @address, @department, @concern)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        // Add parameters safely to prevent SQL injection
                        cmd.Parameters.AddWithValue("@email", FeedbackForm.Email ?? string.Empty);
                        cmd.Parameters.AddWithValue("@address", FeedbackForm.Address ?? string.Empty);
                        cmd.Parameters.AddWithValue("@department", FeedbackForm.Department ?? string.Empty);
                        cmd.Parameters.AddWithValue("@concern", FeedbackForm.Concern ?? string.Empty);
                        await cmd.ExecuteNonQueryAsync();
                    }
                }
                IsSubmitted = true;
                Message = "Your feedback has been submitted successfully!";
            }
            catch (MySqlException ex)
            {
                // Log database errors
                Console.WriteLine(ex.ToString());
                IsSubmitted = false;
                Message = "An error occurred while submitting your feedback. Please try again later.";
                return Page();
            }

            return Page();
        }
    }
}