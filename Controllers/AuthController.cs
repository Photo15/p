using Microsoft.AspNetCore.Mvc;
using FirebaseAdmin.Auth;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace TaxiConnectAssociation.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _config;
        private readonly IHttpClientFactory _httpClientFactory;

        public AuthController(IConfiguration config, IHttpClientFactory httpClientFactory)
        {
            _config = config;
            _httpClientFactory = httpClientFactory;
        }

        // GET: /Auth/Login
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Overview", "Home");

            if (TempData["Success"] != null)
                ViewBag.Success = TempData["Success"];

            if (TempData["RegisteredEmail"] != null)
                ViewBag.RegisteredEmail = TempData["RegisteredEmail"];

            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            try
            {
                var apiKey = _config["Firebase:ApiKey"];
                var client = _httpClientFactory.CreateClient();

                var payload = JsonSerializer.Serialize(new
                {
                    email,
                    password,
                    returnSecureToken = true
                });

                var response = await client.PostAsync(
                    $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}",
                    new StringContent(payload, Encoding.UTF8, "application/json")
                );

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var result = JsonSerializer.Deserialize<JsonElement>(json);
                    var idToken = result.GetProperty("idToken").GetString();

                    var decoded = await FirebaseAdmin.Auth.FirebaseAuth.DefaultInstance.VerifyIdTokenAsync(idToken);

                    HttpContext.Session.SetString("UserEmail", email);
                    HttpContext.Session.SetString("UserId", decoded.Uid);

                    return RedirectToAction("Overview", "Home");
                }
                else
                {
                    var errorBody = await response.Content.ReadAsStringAsync();
                    var errorJson = JsonSerializer.Deserialize<JsonElement>(errorBody);
                    var errorMessage = errorJson
                        .GetProperty("error")
                        .GetProperty("message")
                        .GetString();

                    ViewBag.Error = errorMessage switch
                    {
                        "EMAIL_NOT_FOUND" => "No account found with this email.",
                        "INVALID_PASSWORD" => "Incorrect password.",
                        "INVALID_LOGIN_CREDENTIALS" => "Invalid email or password.",
                        "USER_DISABLED" => "This account has been disabled.",
                        "API key not valid. Please pass a valid API key." => "Firebase API key is not configured. Update Firebase:ApiKey in appsettings.json.",
                        _ => $"Login failed: {errorMessage}"
                    };
                    return View();
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = $"Login error: {ex.Message}";
                return View();
            }
        }

        // GET: /Auth/Register
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Overview", "Home");

            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            try
            {
                // Create user in Firebase
                var userArgs = new UserRecordArgs
                {
                    Email = email,
                    Password = password,
                    EmailVerified = false,
                    Disabled = false
                };

                var userRecord = await FirebaseAdmin.Auth.FirebaseAuth.DefaultInstance.CreateUserAsync(userArgs);

                // Immediately sign them in via REST so they land on Overview
                var apiKey = _config["Firebase:ApiKey"];
                var client = _httpClientFactory.CreateClient();

                var payload = JsonSerializer.Serialize(new
                {
                    email,
                    password,
                    returnSecureToken = true
                });

                var response = await client.PostAsync(
                    $"https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key={apiKey}",
                    new StringContent(payload, Encoding.UTF8, "application/json")
                );

                if (response.IsSuccessStatusCode)
                {
                    HttpContext.Session.SetString("UserEmail", email);
                    HttpContext.Session.SetString("UserId", userRecord.Uid);
                    return RedirectToAction("Overview", "Home");
                }

                // Registered but auto-login failed — send to login with pre-filled email
                TempData["RegisteredEmail"] = email;
                TempData["Success"] = "Account created! Please sign in.";
                return RedirectToAction("Login");
            }
            catch (FirebaseAuthException ex)
            {
                ViewBag.Error = ex.AuthErrorCode switch
                {
                    AuthErrorCode.EmailAlreadyExists => "An account with this email already exists.",
                    _ => "Registration failed. Please try again."
                };
                return View();
            }
        }

        // GET: /Auth/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
