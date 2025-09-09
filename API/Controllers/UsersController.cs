using api.Data;
using api.Dtos;
using api.Entities;
using api.Interfaces;
using api.Repositories;
using api.Services;
using API.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(
        AppDbContext context, 
        UserRepository userRepository, 
        TokenService tokenService, 
        IConfiguration config,
        UserManager<AppUser> userManager,
        IEmailService emailService,
        SignInManager<AppUser> signInManager
    ) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetUsersAsync()
        {
            return await userRepository.GetAllAsync();
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<ActionResult<User?>> GetUserByIdAsync(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user != null)
                return user;
            return NotFound("User not found");
        }

        [HttpPost("login-identity")]
        public async Task<ActionResult<LoginResponseUserDto>> LoginIdentity(LoginDto loginDto)
        {
            var result = await signInManager.PasswordSignInAsync(loginDto.Email, loginDto.Password, loginDto.RememberMe, false);
            
            if (result.Succeeded)
            {
                var email = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var name = User?.FindFirst(ClaimTypes.Name)?.Value;

                return new LoginResponseUserDto
                {
                    Email = email,
                    Jwt = tokenService.CreateJwt(new api.Entities.User
                    {
                        Email = email,
                        Name = name
                    })
                };
            }

            return BadRequest("Invalid login");
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseUserDto>> Login(LoginDto loginDto)
        {
            var user = await context.Users
                .FirstOrDefaultAsync(x => x.Email == loginDto.Email);
            if (user == null) return BadRequest("Invalid login");
            var hmac = new HMACSHA512(user.PasswordSalt);
            if (!user.PasswordHash.SequenceEqual(hmac.ComputeHash(Encoding.UTF8.GetBytes(loginDto.Password)))) return BadRequest("Invalid login");
            return new LoginResponseUserDto
            {
                Email = loginDto.Email,
                Jwt = tokenService.CreateJwt(user)
            };
        }

        [HttpGet("manual-auth")]
        public IActionResult ManualAuth()
        {
            var authHeader = Request.Headers["Authorization"].FirstOrDefault();
            if (authHeader == null || !authHeader.StartsWith("Bearer "))
                return Unauthorized();

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(config["Jwt:Key"]!);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    //RoleClaimType = "UserRole",
                    NameClaimType = ClaimTypes.Email
                }, out var validatedToken);

                // Extract claims
                var email = principal.FindFirst(ClaimTypes.Email)?.Value;
                var name = principal.FindFirst(ClaimTypes.Name)?.Value;

                return Ok(new { email, name });
            }
            catch
            {
                return Unauthorized();
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterUserDto registerUserDto)
        {
            var user = context.Users.FirstOrDefaultAsync(x => x.Email == registerUserDto.Email);
            if (user != null)
            {
                return BadRequest("Email is taken");
            }

            var PwdCrypt = PBKDF2Service.HashPasswordBytes(registerUserDto.Password);

            var newUser = new User
            {
                Email = registerUserDto.Email,
                Name = registerUserDto.FullName,
                PasswordHash = PwdCrypt.hash,
                PasswordSalt = PwdCrypt.salt
            };

            await userRepository.AddAsync(newUser);
            await context.SaveChangesAsync();

            return new UserDto() { Email = registerUserDto.Email, Name = registerUserDto.FullName };
        }

        [HttpPost("register-identity")]
        public async Task<ActionResult> RegisterIdentity(RegisterUserDto registerUserDto)
        {
            var user = new AppUser
            {
                Email = registerUserDto.Email,
                UserName = registerUserDto.Email,
                FullName = registerUserDto.FullName
            };

            var result = await userManager.CreateAsync(user, registerUserDto.Password);
            if (result.Succeeded)
            {
                var confirmationToken = await userManager
                    .GenerateEmailConfirmationTokenAsync(
                        user
                    );
                //var confirmationLink =
                //    Url.PageLink(
                //        pageName: "/api/users/confirm",
                //        values: new { userId = user.Id, token = confirmationToken }
                //    ) ?? "";
                var confirmationLink = $"http://localhost:5149/api/Users/confirm?userId={user.Id}&token={confirmationToken}";

                await emailService.SendAsync(
                    $"<a href={confirmationLink!}>Please click on this link to confirm your address.</a>",
                    "usgarsin@gmail.com",           // send from
                    user.Email!,                    // send to
                    "Pleas confirm your email"
                );

                return Ok("Email confirmation sent");
            }
            else
            {
                return BadRequest("Unable to register");
            }
        }

        [HttpPost("confirm")]
        public async Task ConfirmEmail(string Id, string token)
        {
            var user = await userManager.FindByIdAsync(Id);
            if (user != null)
            {
                await userManager.ConfirmEmailAsync(user, token);
            }
        }
    }

    public class RegisterUserDto
    {
        [EmailAddress]
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Password { get; set; }
    }

    public class SmtpSettings
    {
        public string SmtpRelay { get; set; } = string.Empty;
        public int SmtpPort { get; set; }
        public string SmtpUser { get; set; } = string.Empty;
        public string SmtpPassword { get; set; } = string.Empty;
    }
}
