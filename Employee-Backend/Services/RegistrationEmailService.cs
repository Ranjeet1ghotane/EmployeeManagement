
using EmployeeManagement.API.Interfaces;
using EmployeeManagement.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Memory;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeManagement.API.Services
{
    public class RegistrationEmailService : IRegistrationEmailService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IMemoryCache _cache;

        public RegistrationEmailService(
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            IMemoryCache cache)
        {
            _userManager = userManager;
            _emailService = emailService;
            _cache = cache;
        }

        // Step 1: Check email availability and send verification code.
        public async Task<string?> SendVerificationCodeAsync(string email)
        {
            email = email.Trim();

            var existingUser =
                await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
                return "Email already registered.";

            string cacheKey = GetOtpCacheKey(email);
            string cooldownKey = GetCooldownCacheKey(email);

            if (_cache.TryGetValue(cooldownKey, out _))
                return "Please wait before requesting another code.";

            string code = RandomNumberGenerator
                .GetInt32(100000, 1000000)
                .ToString();

            byte[] codeHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(code)
            );

            var otpData = new RegistrationOtpData(
                codeHash,
                0
            );

            // Temporarily store the hashed code.
            _cache.Set(
                cacheKey,       // Where to store it (unique name)
                otpData,        // What to store (hash + attempts)
                TimeSpan.FromMinutes(10)
            );

            try
            {
                // Reuse your existing Gmail SMTP EmailService.
                await _emailService.SendEmailAsync(
                    email,
                    "EmployeeHub Email Verification",
                    $"Your registration verification code is: {code}. " +
                    "This code expires in 10 minutes."
                );

                // Prevent repeated requests for 60 seconds.
                _cache.Set(
                    cooldownKey,
                    true,
                    TimeSpan.FromSeconds(60)
                );

                return null;
            }
            catch
            {
                _cache.Remove(cacheKey);
                throw;
            }
        }

        // Step 2: Verify OTP and issue a temporary verification token.
        public async Task<string?> VerifyCodeAsync(
            string email,
            string code)
        {
            email = email.Trim();
            //Using the email's cache key,
            //we retrieve the previously stored OTP hash and attempt count.
            string cacheKey = GetOtpCacheKey(email);

            if (!_cache.TryGetValue(
                cacheKey,
                out RegistrationOtpData? otpData))
            {
                return null;
            }

            if (otpData == null || otpData.Attempts >= 5)
            {
                _cache.Remove(cacheKey);
                return null;
            }

            byte[] enteredHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(code.Trim())
            );

            bool isValid = CryptographicOperations.FixedTimeEquals(
                otpData.CodeHash,
                enteredHash
            );

            if (!isValid)
            {
                int attempts = otpData.Attempts + 1;

                if (attempts >= 5)
                {
                    _cache.Remove(cacheKey);
                }
                else
                {
                    _cache.Set(
                        cacheKey,
                        otpData with { Attempts = attempts },
                        TimeSpan.FromMinutes(10)
                    );
                }

                return null;
            }

            // OTP is single-use.
            _cache.Remove(cacheKey);

            // Generate a random verification token.
            string verificationToken = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32)
            )
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

            byte[] tokenHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(verificationToken)
            );

            // Store only the hash of the verification token.
            _cache.Set(
                GetProofCacheKey(email),
                tokenHash,
                TimeSpan.FromMinutes(10)
            );

            return verificationToken;
        }

        // Step 3: Validate and consume the verification token.
        public Task<bool> ConsumeVerificationAsync(
            string email,
            string verificationToken)
        {
            email = email.Trim();

            string cacheKey = GetProofCacheKey(email);

            if (!_cache.TryGetValue(
                cacheKey,
                out byte[]? storedHash) || storedHash == null)
            {
                return Task.FromResult(false);
            }

            byte[] enteredHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(verificationToken)
            );

            bool isValid = CryptographicOperations.FixedTimeEquals(
                storedHash,
                enteredHash
            );

            if (isValid)
            {
                // Token cannot be reused after registration.
                _cache.Remove(cacheKey);
            }

            return Task.FromResult(isValid);
        }

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToUpperInvariant();
        }

        private static string GetOtpCacheKey(string email)
        {
            return $"RegistrationOtp_{NormalizeEmail(email)}";
        }

        private static string GetProofCacheKey(string email)
        {
            return $"RegistrationProof_{NormalizeEmail(email)}";
        }

        private static string GetCooldownCacheKey(string email)
        {
            return $"RegistrationCooldown_{NormalizeEmail(email)}";
        }

        private sealed record RegistrationOtpData(
            byte[] CodeHash,
            int Attempts
        );
    }
}
