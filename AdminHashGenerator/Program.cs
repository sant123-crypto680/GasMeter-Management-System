
using gas_meter_backend.Helpers.Authentication;

Console.WriteLine("==================================");
Console.WriteLine("     GAS METER - ADMIN SETUP");
Console.WriteLine("==================================");

Console.Write("\nEnter Admin password: ");
string password = ReadPassword();

Console.Write("\nConfirm Admin password: ");
string confirmPassword = ReadPassword();

if (string.IsNullOrWhiteSpace(password))
{
    Console.WriteLine("\nPassword cannot be empty.");
    return;
}

if (password != confirmPassword)
{
    Console.WriteLine("\nPasswords do not match.");
    return;
}

// Generate secure PBKDF2 password hash.
string passwordHash =
    PasswordHasherHelper.HashPassword(password);

Console.WriteLine("\n\nPassword hash generated successfully!");
Console.WriteLine("\nCopy this hash and use it in your SQL INSERT:");

Console.WriteLine("\n" + passwordHash);

Console.WriteLine("\nKeep this hash private.");

static string ReadPassword()
{
    string password = "";

    while (true)
    {
        ConsoleKeyInfo key = Console.ReadKey(intercept: true);

        if (key.Key == ConsoleKey.Enter)
            break;

        if (key.Key == ConsoleKey.Backspace)
        {
            if (password.Length > 0)
                password = password[..^1];

            continue;
        }

        if (!char.IsControl(key.KeyChar))
        {
            password += key.KeyChar;
        }
    }

    return password;
}
