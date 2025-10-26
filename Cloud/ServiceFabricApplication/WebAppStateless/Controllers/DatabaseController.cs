using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using System.Runtime.InteropServices;
using WebAppStateless.Models;

namespace WebAppStateless.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DatabaseController : Controller
    {

        private readonly string connectionString = "Server=localhost\\SQLEXPRESS;Database=Cloud;Trusted_Connection=True;";

        [HttpPost("login")]
        public IActionResult Login([FromBody] User user)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username = @username AND Password = @password", conn);
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", user.Password);

                if ((int)cmd.ExecuteScalar() > 0)
                    return Ok();
                else
                    return Unauthorized();
            }
        }
    }
}
