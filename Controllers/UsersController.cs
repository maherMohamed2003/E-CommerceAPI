using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using E_CommerceApi.Authentication;
using E_CommerceApi.Data;
using E_CommerceApi.DTOs.RoleDTO;
using E_CommerceApi.DTOs.User;
using E_CommerceApi.DTOs.UserDTO;
using E_CommerceApi.Migrations;
using E_CommerceApi.Models;
using E_CommerceApi.UsedFunctions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace E_CommerceApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly JWT _jwtoptions;

        public UsersController(AppDbContext db , JWT jwtoptions)
        {
            _db = db;
            _jwtoptions = jwtoptions;
        }
        [HttpGet]
        [Route("GetAllUsers")]
        [Authorize(AuthenticationSchemes = "Bearer")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = _db.Users.Select(u => new DisplayUser
            {
                Username = u.Username,
                Email = u.Email,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Address = u.Address,
                ProfileImage = u.ProfileImage,
                CreatedAt = u.CreatedAt,
                LastUpdatedAt = u.LastUpdatedAt,
                DateOfBirth = u.DateOfBirth,

            }).ToList();
            return Ok(users);
        }

        [HttpGet]
        [Route("GetUserById/{id}")]
        public async Task<IActionResult> GetUserByID(int id)
        {
            var us = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (us == null)
                return NotFound("The User Not Found");
            var display = UserFunctions.MapUserInfo(us);
            return Ok(display);
        }

        [HttpGet]
        [Route("GetUserByUserName/")]
        public async Task<IActionResult> GetUserByUserName(string username)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
            if (user == null)
                return NotFound("The User Not Found");

            var display = UserFunctions.MapUserInfo(user);
            return Ok(display);
        }

        [HttpPost]
        [Route("AddUser/")]
        public async Task<IActionResult> AddUser(AddUser user)
        {
            var checkUser = _db.Users.FirstOrDefault(u => u.Username == user.Username || u.Email == user.Email);
            if (checkUser != null)
            {
                return BadRequest("User with the same username or email already exists.");
            }



            var stream = new MemoryStream();
            await user.ProfileImage.CopyToAsync(stream);

            var hasher = new PasswordHasher<User>();
            var hashedpass = hasher.HashPassword(null, user.Password);

            var u = new Models.User
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Username = user.Username,
                Password = hashedpass,
                Address = user.Address,
                DateOfBirth = user.DateOfBirth,
                ProfileImage = stream.ToArray()
            };
            await _db.Users.AddAsync(u);
            _db.SaveChanges();
            return Ok();
        }

        [HttpPut]
        [Route("UpdateUser/{id}")]
        public async Task<IActionResult> UpdateUser(int id, UpdateUser user)
        {
            var existsUser = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existsUser == null)
                return NotFound("The User Not Found");

            var hasher = new PasswordHasher<User>();
            var hashedpassword = hasher.HashPassword(null, user.Password);

            var stream = new MemoryStream();
            await user.ProfileImage.CopyToAsync(stream);
            existsUser.Username = user.Username;
            existsUser.Email = user.Email;
            existsUser.Password = hashedpassword;
            existsUser.FirstName = user.FirstName;
            existsUser.LastName = user.LastName;
            existsUser.Address = user.Address;
            existsUser.ProfileImage = stream.ToArray();
            existsUser.DateOfBirth = user.DateOfBirth;
            existsUser.LastUpdatedAt = DateTime.Now;
            await _db.SaveChangesAsync();

            var display = UserFunctions.MapUserInfo(existsUser);
            return Ok(display);

        }

        [HttpPost]
        [Route("AddRole/{id}")]
        public async Task<IActionResult> AddRole(int id, string role)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound("The User Not Found");
            var userRole = new Role
            {
                UserId = id,
                RoleName = role
            };
            await _db.Roles.AddAsync(userRole);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        [Route("GetUserRoles/{id}")]
        public async Task<IActionResult> GetAllRoles(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound("The User Is Not Found!");

            var roles = _db.Roles.Where(r => r.UserId == id).Select(x => x.RoleName).ToList();

            var rolesDto = new DisplayRole
            {
                UserName = user.Username,
                Roles = roles
            };
            return Ok(rolesDto);
        }

        [HttpDelete]
        [Route("DeleteRole/{id}/role/{rolename}")]
        public async Task<IActionResult> DeleteRole(int id, string rolename)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound("The User Is Not Found!");
            var role = await _db.Roles.FirstOrDefaultAsync(r => r.UserId == id && r.RoleName.ToLower() == rolename.ToLower());
            if (role == null)
                return NotFound("The Role Is Not Found!");
            _db.Roles.Remove(role);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete]
        [Route("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound("The User Not Found");

            var roles = _db.Roles.Where(r => r.UserId == id).ToList();
            _db.Roles.RemoveRange(roles);


            var products =  _db.Products.Where(r => r.SellerId == id).ToList();
            
            var images =  _db.ProductImages.Where(pi => products.Select(p => p.Id).Contains(pi.ProductId)).ToList();
            _db.ProductImages.RemoveRange(images);
            
            var reviews = _db.Reviews.Where(rv => products.Select(p => p.Id).Contains(rv.ProductId)).ToList();
            _db.Reviews.RemoveRange(reviews);

            _db.Products.RemoveRange(products);


            _db.Users.Remove(user);
            await _db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [Route("Login/")]
        public async Task<IActionResult> Login(Login login)
        {

            var user = await _db.Users.FirstOrDefaultAsync(l => login.Username == l.Username);

            var hasher = new PasswordHasher<User>();

            var verify = hasher.VerifyHashedPassword(
                user,
                user.Password,
                login.Password
            );

            if (user == null || verify == PasswordVerificationResult.Failed)
                return Unauthorized("Wrong Email Or Password");

            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Issuer = _jwtoptions.Issuer,
                Expires = DateTime.Now.AddSeconds(20),
                Audience = _jwtoptions.Audience,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtoptions.Key)),SecurityAlgorithms.HmacSha256),
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.NameIdentifier , login.Username)
                }),
            };
            var securityToken = tokenHandler.CreateToken(tokenDescriptor);
            var accessToken = tokenHandler.WriteToken(securityToken);
            RefreshToken refreshToken;
            if (user.RefreshTokens.Any(r => r.IsActive))
            {
                refreshToken = user.RefreshTokens.FirstOrDefault(r => r.IsActive);
            }
            else
            {
                refreshToken = RefreshToken.GenerateRefreshToken();
                user.RefreshTokens.Add(refreshToken);
            }
            _db.SaveChanges();
            return Ok(new
            {
                accessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        
    }
}
