using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        // In-memory "database" – static so data persists across requests during runtime.
        private static readonly List<User> _users = new()
        {
            new User { Id = 1, Username = "alice",   Email = "alice@example.com",   Role = "Admin" },
            new User { Id = 2, Username = "bob",     Email = "bob@example.com",     Role = "User"  },
            new User { Id = 3, Username = "charlie", Email = "charlie@example.com", Role = "User"  }
        };

        private static int _nextId = 4;

        // ─── GET /api/users ──────────────────────────────────────────────────────
        /// <summary>Retrieve all users.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<User>> GetAllUsers()
        {
            return Ok(_users);
        }

        // ─── GET /api/users/{id} ─────────────────────────────────────────────────
        /// <summary>Retrieve a single user by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> GetUserById(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);

            if (user is null)
                return NotFound(new { message = $"User with ID {id} not found." });

            return Ok(user);
        }

        // ─── POST /api/users ─────────────────────────────────────────────────────
        /// <summary>Create a new user. Validates model before saving.</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<User> CreateUser([FromBody] User newUser)
        {
            // ModelState validation is automatically enforced by [ApiController],
            // but we also check for duplicate emails explicitly.
            if (_users.Any(u => u.Email.Equals(newUser.Email, StringComparison.OrdinalIgnoreCase)))
                return BadRequest(new { message = "A user with this email already exists." });

            newUser.Id = _nextId++;
            _users.Add(newUser);

            return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
        }

        // ─── PUT /api/users/{id} ─────────────────────────────────────────────────
        /// <summary>Update an existing user by ID.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> UpdateUser(int id, [FromBody] User updatedUser)
        {
            // Copilot debug fix: use FirstOrDefault to locate the existing record
            // instead of searching by index, which previously caused duplicates.
            var existingUser = _users.FirstOrDefault(u => u.Id == id);

            if (existingUser is null)
                return NotFound(new { message = $"User with ID {id} not found." });

            // Prevent email hijacking from another user
            if (_users.Any(u => u.Id != id &&
                                 u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
                return BadRequest(new { message = "Email is already in use by another user." });

            existingUser.Username = updatedUser.Username;
            existingUser.Email    = updatedUser.Email;
            existingUser.Role     = updatedUser.Role;

            return Ok(existingUser);
        }

        // ─── DELETE /api/users/{id} ──────────────────────────────────────────────
        /// <summary>Remove a user by ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteUser(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);

            if (user is null)
                return NotFound(new { message = $"User with ID {id} not found." });

            _users.Remove(user);

            return Ok(new { message = $"User with ID {id} has been deleted." });
        }
    }
}
