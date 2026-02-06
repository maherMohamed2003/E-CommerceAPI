using E_CommerceApi.DTOs.User;
using E_CommerceApi.DTOs.UserDTO;
using E_CommerceApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace E_CommerceApi.UsedFunctions
{
    public static class UserFunctions
    {
        private static readonly string[] AllowedExtentionsForImages = { ".jpg", ".jpeg", ".png" };
        private static readonly int maxImageSizeInBytes = 5 * 1024 * 1024;

        public static DisplayUser MapUserInfo(User u)
        {
            var user = new DisplayUser
            {
                Username = u.Username,
                FirstName = u.FirstName,
                LastName = u.LastName,
                DateOfBirth = u.DateOfBirth,
                Email = u.Email,
                CreatedAt = u.CreatedAt,
                LastUpdatedAt = u.LastUpdatedAt,
                ProfileImage = u.ProfileImage,
                Address = u.Address
            };
            return user;
        }

    }
}
