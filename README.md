# User Management API

A fully-featured **ASP.NET Core Web API** project built as a final semester assignment.  
Implements complete CRUD operations, data validation, and custom middleware.

---

## 🚀 Features

| Feature | Details |
|---|---|
| **CRUD Endpoints** | GET, POST, PUT, DELETE for `/api/users` |
| **Data Validation** | `[Required]`, `[EmailAddress]`, `[StringLength]` annotations on the `User` model |
| **Logging Middleware** | Logs every request's HTTP method and path to the console |
| **Auth Middleware** | Checks for `X-Api-Key` header; returns `401 Unauthorized` if missing |
| **In-Memory Store** | Static `List<User>` acts as a mock database — no setup required |
| **Swagger UI** | Interactive docs at `/swagger` |

---

## 📁 Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs    # CRUD endpoints
├── Middleware/
│   ├── LoggingMiddleware.cs  # Logs all incoming requests
│   └── ApiKeyMiddleware.cs   # Simulated authentication
├── Models/
│   └── User.cs               # User model with Data Annotations
├── Program.cs                # App entry point & middleware pipeline
└── README.md
```

---

## 🔑 Authentication

All API requests require the `X-Api-Key` header:

```
X-Api-Key: my-secret-api-key
```

Swagger UI has a built-in **Authorize** button where you can enter the key.

---

## 📖 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/users` | Retrieve all users |
| GET | `/api/users/{id}` | Retrieve a user by ID |
| POST | `/api/users` | Create a new user |
| PUT | `/api/users/{id}` | Update an existing user |
| DELETE | `/api/users/{id}` | Delete a user |

### Sample Request Body (POST / PUT)

```json
{
  "username": "john",
  "email": "john@example.com",
  "role": "User"
}
```

---

## ▶️ Running Locally

```bash
cd UserManagementAPI
dotnet run
```

Open your browser at: **http://localhost:5000/swagger**

---

## 🐛 Copilot Debugging Log

> **Requirement:** Demonstrate how GitHub Copilot / Gemini was used to debug a real issue.

### Bug: PUT Endpoint Creating Duplicates Instead of Updating

**Problem:** My initial implementation of the `PUT /api/users/{id}` endpoint was using  
`_users[index] = updatedUser` with a manually tracked index. When the index was off-by-one  
the endpoint silently created a new entry at the wrong position, causing duplicates.

**Fix:** I asked Copilot:  
*"Why is my List update logic failing and creating duplicates instead of modifying the existing record?"*

Copilot identified that I was using an incorrect index lookup. It suggested:
```csharp
// ❌ Buggy approach – relied on a separate manual counter that was off
_users[_users.Count] = updatedUser;

// ✅ Copilot's fix – use FirstOrDefault to find the actual object reference
var existingUser = _users.FirstOrDefault(u => u.Id == id);
if (existingUser is null) return NotFound();
existingUser.Username = updatedUser.Username;
existingUser.Email    = updatedUser.Email;
existingUser.Role     = updatedUser.Role;
```

This fixed the bug entirely. Modifying the object reference directly updates the item in the list without creating duplicates.

---

## 👤 Author

**Henil** — Sem 5 .NET Project  
GitHub: [henil7781](https://github.com/henil7781)
