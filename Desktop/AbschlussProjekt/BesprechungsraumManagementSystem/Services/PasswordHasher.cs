using Konscious.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;

namespace BesprechungsraumManagementSystem.Services
{
    public class PasswordHasher
    {
        private readonly ILogger<PasswordHasher> _logger;

        // Primary constructor
        public PasswordHasher(ILogger<PasswordHasher> logger)
        {
            _logger = logger;
        }
        public string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var hasher = new Argon2id(Encoding.UTF8.GetBytes(password)))
            {
                hasher.Salt = salt;
                hasher.DegreeOfParallelism = PasswordHasherParameters.DefaultParallelism;
                hasher.MemorySize = PasswordHasherParameters.DefaultMemorySize;
                hasher.Iterations = PasswordHasherParameters.DefaultIterations;

                byte[] hash = hasher.GetBytes(PasswordHasherParameters.DefaultHashLength);

                string saltBase64 = Convert.ToBase64String(salt);
                string hashBase64 = Convert.ToBase64String(hash);

                return $"{PasswordHasherParameters.DefaultIterations}.{PasswordHasherParameters.DefaultMemorySize}.{PasswordHasherParameters.DefaultParallelism}." +
                    $"{PasswordHasherParameters.DefaultHashLength}.{saltBase64}.{hashBase64}";
            }
        }
        public bool VerifyPassword(string enteredPassword, string storedHash)
        {
            string[] parts = storedHash.Split('.');
            if (parts.Length != PasswordHasherParameters.ExpectedPartsLength)
            {
                _logger.LogError("Invalid stored hash format.");
                return false;
            }

            if (!int.TryParse(parts[PasswordHasherParameters.IterationsIndex], out int iterations) ||
                !int.TryParse(parts[PasswordHasherParameters.MemorySizeIndex], out int memorySize) ||
                !int.TryParse(parts[PasswordHasherParameters.ParallelismIndex], out int parallelism) ||
                !int.TryParse(parts[PasswordHasherParameters.HashLengthIndex], out int hashLength))
            {
                _logger.LogError("Invalid stored hash parameters.");
                return false;
            }

            byte[] salt;
            byte[] storedHashBytes;

            try
            {
                salt = Convert.FromBase64String(parts[PasswordHasherParameters.SaltIndex]);
                storedHashBytes = Convert.FromBase64String(parts[PasswordHasherParameters.HashIndex]);
            }
            catch (FormatException ex)
            {
                _logger.LogError(ex, "Invalid Base64 format in stored hash.");
                return false;
            }

            if (iterations != PasswordHasherParameters.DefaultIterations ||
                memorySize != PasswordHasherParameters.DefaultMemorySize ||
                parallelism != PasswordHasherParameters.DefaultParallelism ||
                hashLength != PasswordHasherParameters.DefaultHashLength)
            {
                _logger.LogError("Stored hash parameters do not match expected values.");
                return false;
            }

            using (var hasher = new Argon2id(Encoding.UTF8.GetBytes(enteredPassword)))
            {
                hasher.Salt = salt;
                hasher.DegreeOfParallelism = parallelism;
                hasher.MemorySize = memorySize;
                hasher.Iterations = iterations;

                byte[] hash = hasher.GetBytes(hashLength);

                return CryptographicOperations.FixedTimeEquals(hash, storedHashBytes);
            }
        }
    }
}
