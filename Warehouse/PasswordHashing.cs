using System.Security.Cryptography;

static class PasswordHashing
{
    private const int SALT_SIZE = 16; // salt size
    private const int KEY_SIZE = 32; // final hash size
    private const int ITERATIONS = 100000;
    private static readonly HashAlgorithmName hashAlgorithmName = HashAlgorithmName.SHA256;

    public static (string hash, string salt) HashPassword(string password)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(SALT_SIZE);

        byte[] hashBytes = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, ITERATIONS, hashAlgorithmName, KEY_SIZE);

        string salt = Convert.ToBase64String(saltBytes);
        string hash = Convert.ToBase64String(hashBytes);

        return (hash, salt);
    }

    public static bool VerifyPassword(string user_password, string stored_user_password_hash, string stored_user_salt_hash)
    {
        byte[] stored_user_salt_hash_bytes = Convert.FromBase64String(stored_user_salt_hash);
        byte[] stored_user_password_hash_bytes = Convert.FromBase64String(stored_user_password_hash);

        byte[] user_password_hash_bytes = Rfc2898DeriveBytes.Pbkdf2(user_password, stored_user_salt_hash_bytes, ITERATIONS, hashAlgorithmName, KEY_SIZE);

        return CryptographicOperations.FixedTimeEquals(stored_user_password_hash_bytes, user_password_hash_bytes);
    }
}
