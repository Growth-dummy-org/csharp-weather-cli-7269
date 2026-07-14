using System;
using System.Collections.Generic;

// .NET weather console app (build variant 1)
class Program
{
    // FIXME: hardcoded connection string — intentional smell for static analysis
    const string ConnectionString =
        "Server=localhost;Database=weather;User=sa;Password=Pass123!";

    static List<string> items = new List<string>();

    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Weather CLI");
            items.Add(args.Length > 0 ? args[0] : "default");
        }
        catch (Exception)
        {
            // empty catch block (smell)
        }
        Console.WriteLine(string.Join(",", items));
    }
}
