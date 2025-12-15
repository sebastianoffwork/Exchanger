using Exchanger;


/*
 * Where all transactions will be saved.
 */
const string FILE = "transactions.txt";

/*
 * Exchange rate. What 1 euro corresponds to.
 */
const decimal RATE = 11.5m;

List<Transaction> history = File.Exists(FILE)
    ? [.. File.ReadAllLines(FILE).Select(Transaction.Parse)]
    : [];

Console.WriteLine("Exchanger 1.0.0");

/*
 * If you are a student, you get no fee.
 */
Console.WriteLine("Are you a student (y/n)?");
IFeeStrategy strategy = Console.ReadLine() is "y" or "Y"
    ? new StudentFeeStrategy()
    : new FixedFeeStrategy();

while (true)
{
    Console.WriteLine($"\nBalance: {history.Sum(x => x.Noks):F2} NOK. Rate: {RATE}");
    Console.Write("Enter EUR to exchange (or 'exit'): ");

    string? input = Console.ReadLine();

    if (input is "exit" or "quit") break;

    if (!decimal.TryParse(input, out decimal euros))
    {
        Print("Please enter a valid number.", ConsoleColor.Red);
        continue;
    }

    if (euros < 0)
    {
        Print("Bad joke.", ConsoleColor.Red);
        continue;
    }

    decimal rawNoks = euros * RATE;
    decimal fee = strategy.Fee(rawNoks);
    decimal finalNoks = rawNoks - fee;

    if (finalNoks < 0)
    {
        Print("Not enough money for commission.", ConsoleColor.Red);
        continue;
    }

    Print($"You get {finalNoks:F2} NOK (Fee: {fee:F2})", ConsoleColor.Cyan);

    var t = new Transaction(euros, finalNoks, DateTime.Now);
    history.Add(t);
    File.AppendAllText(FILE, t.ToCsv() + Environment.NewLine);
}

foreach (var (eur, nok, date) in history)
{
    Console.WriteLine($"{date:t}: {eur} EUR -> {nok} NOK");
}

static void Print(string s, ConsoleColor color)
{
    Console.ForegroundColor = color;
    Console.WriteLine(s);
    Console.ResetColor();
}