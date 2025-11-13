namespace _11_14_csharp_basic_oppgave_2;

using System.Globalization;
using System.Reflection.Metadata;
using Spectre.Console;
using Spectre.Console.Cli;

class Program
{
    static void Main(string[] args)
    {
        // Input for userName
        string userName = AnsiConsole.Prompt(new TextPrompt<string>("[#9996ab]Enter username:[/]"));
        Console.WriteLine();
    
        // Variable for date and time
        DateTime dateTimeNow = DateTime.Now;
        // AnsiConsole.Write(new Markup($"[red]Current date and time: {dateTimeNow}[/]").Justify(Justify.Center));

        // Panel
        var panel = new Panel($"[red]{dateTimeNow}[/]");
        panel.Header = new PanelHeader(" Date and Time ").Justify(Justify.Center);
        panel.Border = BoxBorder.Heavy;
        panel.Padding = new Padding(1, 1, 1, 1);
        AnsiConsole.Write(new Align(panel, HorizontalAlignment.Center));
        Console.WriteLine();
        Console.WriteLine();

        // Creates a dictionary for strings
        Dictionary<int, string> dict = new Dictionary<int, string>();

        // Values passing to dictionary
        dict.Add(1, "Good morning to you " + userName + " ☕!");
        dict.Add(2, "Hope you enjoy your afternoon " + userName + " 💻!");
        dict.Add(3, "Good evening" + userName + "🍽️🏞️!");
        dict.Add(4, "Have a good night " + userName + " 🛌💤!");

        // Variable for hours. This will be used in methods
        int hours = dateTimeNow.Hour;

        // Statements for hours
        if (hours >= 5 && hours < 12)
        {
            string greetMessage = dict[1];
            foreach (char i in greetMessage)
            AnsiConsole.Write(new Markup($"[#96d3ff]{greetMessage}[/]").Justify(Justify.Center));
        }

        else if (hours >= 12 && hours < 17)
        {
            string greetMessage = dict[2];
            AnsiConsole.Write(new Markup($"[#faf02d]{greetMessage}[/]").Justify(Justify.Center));
        }

        else if (hours >= 17 && hours < 21)
        {
            string greetMessage = dict[3];
            AnsiConsole.Write(new Markup($"[#7efc4c]{greetMessage}[/]").Justify(Justify.Center));
        }

        else
        {
            string greetMessage = dict[4];
            AnsiConsole.Write(new Markup($"[#220da8]{greetMessage}[/]").Justify(Justify.Center));
        }
        Console.WriteLine();
        Console.WriteLine();
    }
}

