using ExtensionMembers;

string email = "user@example.com";
Console.WriteLine(email.IsEmail); // True

var settings = new Dictionary<string, string> { ["theme"] = "dark" };
Console.WriteLine(settings["theme", "light"]); // dark
Console.WriteLine(settings["font", "Arial"]); // Arial