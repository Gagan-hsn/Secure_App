

using System;
using Secure_App;

class Program
{
    static void Main()
    {
        try
        {
            Logger.LogInfo("Application started");

            Console.WriteLine("Register a new user");

            Console.Write("Username: ");
            string? usernameInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(usernameInput))
            {
                Console.WriteLine("Username cannot be empty.");
                return;
            }

            Console.Write("Password: ");
            string? passwordInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(passwordInput))
            {
                Console.WriteLine("Password cannot be empty.");
                return;
            }

            var user = new User { Username = usernameInput };
            user.Register(passwordInput);
            Logger.LogInfo($"User {usernameInput} registered.");

            Console.WriteLine("Log in now");

            Console.Write("Password: ");
            string? loginPassword = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(loginPassword))
            {
                Console.WriteLine("Login password cannot be empty.");
                return;
            }

            if (user.Authenticate(loginPassword))
            {
                Console.WriteLine("Login successful!");
                Logger.LogInfo($"User {usernameInput} logged in successfully.");
            }
            else
            {
                Console.WriteLine("Login failed.");
                Logger.LogInfo($"User {usernameInput} failed to log in.");
            }

            // Example of encryption
            string sensitive = "MySecretInfo";
            string encrypted = Encryption_Helper.Encrypt(sensitive);
            string decrypted = Encryption_Helper.Decrypt(encrypted);

            Console.WriteLine($"Encrypted: {encrypted}");
            Console.WriteLine($"Decrypted: {decrypted}");
        }
        catch (Exception ex)
        {
            Logger.LogError("Unhandled Exception: " + ex.Message);
        }
    }
}
