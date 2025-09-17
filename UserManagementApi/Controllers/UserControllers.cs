using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;


namespace UserManagementAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private static List<User> users = new()
        {
            new User { Id = 1, FullName = "Aravind Elumalai", Email = "aravind@example.com", Role = "Analyst" },
            new User { Id = 2, FullName = "Panchami Rajesh", Email = "panchami@example.com", Role = "Manager" }
        };

        [HttpGet]
        public ActionResult<IEnumerable<User>> GetUsers(int page = 1, int pageSize = 10)
        {
            try
            {
                var pagedUsers = users.Skip((page - 1) * pageSize).Take(pageSize).ToList();
                return Ok(pagedUsers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to retrieve users.", Details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public ActionResult<User> GetUserById(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { Message = $"User with ID {id} not found." });

                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred.", Details = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                newUser.Id = users.Max(u => u.Id) + 1;
                users.Add(newUser);
                return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to create user.", Details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { Message = $"User with ID {id} not found." });

                user.FullName = updatedUser.FullName;
                user.Email = updatedUser.Email;
                user.Role = updatedUser.Role;

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to update user.", Details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return NotFound(new { Message = $"User with ID {id} not found." });

                users.Remove(user);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "Failed to delete user.", Details = ex.Message });
            }
        }
    }
}
