
using EmployeeManagement.API.Interfaces;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagement.API.Services
{
    /// <summary>
    /// Handles forgot password, verification code validation,
    /// and password reset operations.
    /// </summary>
    public class PasswordService : IPasswordService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;

        /// <summary>
        /// Initializes PasswordService with required dependencies.
        /// </summary>
        public PasswordService(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _emailService = emailService;
            _cache = cache;
        }

        /// <summary>
        /// Generates a verification code and sends it to the user's email.
        /// </summary>
        public async Task<string?> ForgotPasswordAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);

            // Return a generic response to avoid revealing whether an account exists.
            const string response =
                "If an account exists with this email, a verification code has been sent.";

            if (user == null)
                return response;

            // Generate a secure six-digit verification code.
            string code = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();

            // Generate an ASP.NET Core Identity password reset token.
            string resetToken =
                await _userManager.GeneratePasswordResetTokenAsync(user);

            // Hash the verification code before storing it.
            byte[] codeHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(code));

            // Send the verification code through Gmail.
            await _emailService.SendEmailAsync(
                email,
                "Password Reset Verification Code",
                $"Your password reset verification code is: {code}. " +
                "This code is valid for 10 minutes."
            );

            // Store the hashed code and Identity token temporarily.
            var resetData = new PasswordResetData(
                codeHash,
                resetToken,
                user.Id
            );

            string cacheKey = GetCacheKey(email);

            _cache.Set(
                cacheKey,
                resetData,
                TimeSpan.FromMinutes(10)
            );

            return response;
        }

        /// <summary>
        /// Checks whether the entered verification code is valid.
        /// </summary>
        public Task<bool> VerifyCodeAsync(string email, string code)
        {
            string cacheKey = GetCacheKey(email);

            if (!_cache.TryGetValue(
                cacheKey, out PasswordResetData? resetData))
            {
                return Task.FromResult(false);
            }

            byte[] enteredCodeHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(code.Trim()));

            bool isValid = CryptographicOperations.FixedTimeEquals(
                resetData.CodeHash,
                enteredCodeHash
            );

            return Task.FromResult(isValid);
        }

        /// <summary>
        /// Resets the user's password after validating the verification code.
        /// </summary>
        public async Task<string?> ResetPasswordAsync(
            string email,
            string code,
            string newPassword)
        {
            // Verify the code before resetting the password.
            bool isValid = await VerifyCodeAsync(email, code);

            if (!isValid)
                return "Invalid or expired verification code.";

            string cacheKey = GetCacheKey(email);

            _cache.TryGetValue(
                cacheKey, out PasswordResetData? resetData);

            var user = await _userManager.FindByEmailAsync(email);

            if (user == null || user.Id != resetData!.UserId)
                return "Unable to reset password.";

            // Reset password using ASP.NET Core Identity.
            var result = await _userManager.ResetPasswordAsync(
                user,
                resetData.IdentityToken,
                newPassword
            );

            if (!result.Succeeded)
            {
                return string.Join(
                    ", ",
                    result.Errors.Select(error => error.Description)
                );
            }

            // Remove the verification data after successful reset.
            _cache.Remove(cacheKey);

            return null;
        }

        /// <summary>
        /// Creates a consistent cache key for the user's email.
        /// </summary>
        private static string GetCacheKey(string email)
        {
            return $"PasswordReset_{email.Trim().ToUpperInvariant()}";
        }

        /// <summary>
        /// Stores temporary password reset information.
        /// </summary>
        private sealed record PasswordResetData(
            byte[] CodeHash,
            string IdentityToken,
            string UserId
        );
    }
}
