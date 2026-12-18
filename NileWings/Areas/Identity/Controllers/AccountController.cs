using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace NileWings.Areas.Identity.Controllers
{
    [Area("Identity")]
    public class AccountController : Controller
    {
        private readonly INileWingsStore _store;
        private readonly IPasswordHasher<ApplicationUser> _passwordHasher;
        private readonly ILoyaltyRepository _loyaltyRepository;

        public AccountController(
            INileWingsStore store,
            IPasswordHasher<ApplicationUser> passwordHasher,
            ILoyaltyRepository loyaltyRepository)
        {
            _store = store;
            _passwordHasher = passwordHasher;
            _loyaltyRepository = loyaltyRepository;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterVM registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View(registerVM);
            }

            var email = registerVM.Email.Trim();
            var userName = registerVM.UserName.Trim();

            if (_store.Users.Any(u => u.Email.ToLower() == email.ToLower()))
            {
                ModelState.AddModelError(nameof(registerVM.Email), "An account with that email already exists.");
                return View(registerVM);
            }
            if (_store.Users.Any(u => u.UserName.ToLower() == userName.ToLower()))
            {
                ModelState.AddModelError(nameof(registerVM.UserName), "That user name is taken.");
                return View(registerVM);
            }

            var user = new ApplicationUser
            {
                Name = registerVM.Name.Trim(),
                UserName = userName,
                Email = email,
                PhoneNumber = registerVM.PhoneNumber,
                Role = CD.CUSTOMER_ROLE,
                CreatedAt = DateTime.UtcNow
            };
            user.PasswordHash = _passwordHasher.HashPassword(user, registerVM.Password);

            await _store.AddAsync(user);
            await _store.CommitAsync();

            // The loyalty account needs a tier to exist. With no tiers configured the account is
            // simply created later, on the first page that needs it.
            await _loyaltyRepository.EnsureAccountAsync(user.Id);

            await SignInAsync(user);
            TempData["Successful_Notification"] = "Registration Successful";
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            if (!ModelState.IsValid)
            {
                return View(loginVM);
            }

            var key = loginVM.UserNameOrEmail.Trim().ToLower();
            var user = _store.Users.FirstOrDefault(u => u.Email.ToLower() == key || u.UserName.ToLower() == key);

            if (user is null)
            {
                ModelState.AddModelError("", "invalid userName or Email or Password");
                return View(loginVM);
            }

            var check = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginVM.Password);
            if (check == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "invalid userName or Email or Password");
                return View(loginVM);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "this account is disabled");
                return View(loginVM);
            }

            if (check == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _passwordHasher.HashPassword(user, loginVM.Password);
                await _store.CommitAsync();
            }

            await SignInAsync(user, loginVM.RememberMe);
            TempData["Successful_Notification"] = "Login Successfully";

            if (user.Role == CD.ADMIN_ROLE || user.Role == CD.AGENT_ROLE)
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction(nameof(Customer.Controllers.HomeController.Index), "Home", new { area = "Customer" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            TempData["Successful_Notification"] = "Logged out";
            return RedirectToAction("Index", "Home", new { area = "Customer" });
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        private async Task SignInAsync(ApplicationUser user, bool rememberMe = false)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.Email, user.Email),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = rememberMe });
        }
    }
}
