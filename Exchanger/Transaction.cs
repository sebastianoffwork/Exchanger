namespace Exchanger;

internal record Transaction(decimal Euros, decimal Noks, DateTime Date)
{
    public string ToCsv() => $"{Date};{Euros};{Noks}";

    public static Transaction Parse(string line)
    {
        var parts = line.Split(';');

        /*
         * Convert all parts to types.
         * parts[0] -- DateTime
         * parts[1] -- decimal
         * parts[2] -- decimal
         */
        return new Transaction(
            decimal.Parse(parts[1]),
            decimal.Parse(parts[2]),
            DateTime.Parse(parts[0])
        );
    }
}