namespace Hospital_Management_System;
using System;
using System.Net;
using System.Net.Mail;
using System.Globalization;
using System.Text.RegularExpressions;

/// <summary>
/// Contains helper methods for the Hospital Management System.
/// </summary>
public class Utils
{
    /// <summary>
    /// The width of the menu.
    /// </summary>
    public static readonly int MENU_WIDTH = 60;
    /// <summary>
    /// The name of the program.
    /// </summary>
    public static readonly string PROGRAM_NAME = "DOTNET Hospital Management System";
    /// <summary>
    /// The email and password of the system email to send confirmation email to users.
    /// </summary>
    private static readonly string SYSTEM_EMAIL = "dpnam0911@gmail.com";
    private static readonly string SYSTEM_PASSWORD = "dpnam0911";
    /// <summary>
    /// The pattern to validate an email.
    /// </summary>
    private static readonly string EMAIL_PATTERN = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"; // here is the pattern 

    /// <summary>
    /// Converts a string to title case.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public static string ToTitleCase(string input)
    {
        return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(input.ToLower()); //fix input format for name and address 
    }

    /// <summary>
    /// Centers a string in a given width.
    /// </summary>
    /// <param name="input"></param>
    /// <param name="width"></param>
    /// <returns></returns>
    public static string CenterText(string input, int width)
    {
        return string.Format("{0," + ((width / 2) + (input.Length / 2)) + "}", input);
    }

    /// <summary>
    /// Creates a dash line of a given width.
    /// </summary>
    /// <param name="width"></param>
    /// <returns></returns>
    public static string DashLine(int width) 
    {
        return new string('-', width);
    }

    /// <summary>
    /// Creates a welcome message for the user.
    /// </summary>
    /// <param name="name"></param>
    public static void Welcome(string name)
    {
        Console.WriteLine($"Welcome to {PROGRAM_NAME}, {name}!\n");
    }

    /// <summary>
    /// Shows the console header.
    /// </summary>
    /// <param name="interfaceName"></param>
    public static void ShowConsoleHeader(string interfaceName)
    {
        Console.WriteLine(DashLine(MENU_WIDTH));
        Console.WriteLine(CenterText(PROGRAM_NAME, MENU_WIDTH));
        Console.WriteLine(DashLine(MENU_WIDTH));
        Console.WriteLine(CenterText(interfaceName, MENU_WIDTH));
        Console.WriteLine(DashLine(MENU_WIDTH));
        Console.WriteLine();
    }

    /// <summary>
    /// Gets a password from the user yet hides the input.
    /// </summary>
    /// <returns></returns>
    public static string GetPassword(string prompt) // data validation for password 
    {
        Console.Write(prompt);
        string password = "";
        ConsoleKeyInfo key;
        // Keep reading until enter is pressed
        do
        {
            key = Console.ReadKey(true);

            // If use press any key other than backspace or enter, append it to the password
            // and write a * to the screen
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
            {
                password += key.KeyChar;
                Console.Write("*");
            }
            // If user presses backspace, remove the last character from the password
            else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                // Remove the last character from the password
                password = password.Substring(0, password.Length - 1);
                // Clear the character and move the cursor back
                Console.Write("\b \b");
            }
        } while (key.Key != ConsoleKey.Enter);

        Console.WriteLine();

        return password;
    }

    /// <summary>
    /// Gets a string from the user.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static string GetString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    /// <summary>
    /// Gets an integer from the user.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static int GetInt(string prompt) //data validation for every number. whenever using num have to use this
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        // If the input is an integer, return it. Otherwise, ask the user to try again.
        if (int.TryParse(input, out int number))
        {
            return number;
        }
        else
        {
            Console.WriteLine("Invalid input. Please try again.");
            return GetInt(prompt);
        }
    }

    /// <summary>
    /// Check if a string is a valid email.
    /// </summary>
    /// <param name="email"></param>
    /// <returns></returns>
    public static Boolean IsValidEmail(string email) // data valid for email, helper function for Get_email 
    {
        return Regex.IsMatch(email, EMAIL_PATTERN); // email match with the pattern to be valid 
    }

    /// <summary>
    /// Gets a email string from the user. Keep asking until the input is a valid email.
    /// </summary>
    /// <param name="prompt"></param>
    /// <returns></returns>
    public static string GetEmail(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine() ?? "";

        // If the input is an email, return it. Otherwise, ask the user to try again.
        if (IsValidEmail(input))
        {
            return input; // check if input valid or not 
        }
        else
        {
            Console.WriteLine("Invalid email. Please try again.");
            return GetEmail(prompt);    // recursion recall again  
        }
    }

    /// <summary>
    /// Pauses the program until the user presses any key.
    /// </summary>
    public static void Pause()
    {
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
    }

    /// <summary>
    /// Sends an email to a given email address.
    /// </summary>
    /// <param name="email"></param>
    /// <param name="subject"></param>
    /// <param name="body"></param>
    public static void SendEmail(string email, string subject, string body)
    {
        Console.WriteLine($"Sending email to {email}...");
        // Create a new SmtpClient instance
        SmtpClient client = new SmtpClient("smtp.gmail.com", 587)
        {
            // Enable SSL
            EnableSsl = true,
            // Set the delivery method to Network
            DeliveryMethod = SmtpDeliveryMethod.Network,
            // Set the credentials
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(SYSTEM_EMAIL, SYSTEM_PASSWORD)
        };

        // Create a new MailMessage instance
        MailMessage message = new MailMessage(SYSTEM_EMAIL, email)
        {
            // Set the subject and body
            Subject = subject,
            Body = body
        };

        // Send the email
        try // using try and catch to handle the exception when the email could not be send / prevent crash 
        {
            client.Send(message);
            Console.WriteLine("Confirmation email sent successfully.");
        }
        catch (Exception)
        {
        }
    }
}
