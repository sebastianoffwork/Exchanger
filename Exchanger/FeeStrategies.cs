namespace Exchanger;

internal class FixedFeeStrategy : IFeeStrategy
{
    public decimal Fee(decimal amountInNoks)
    {
        return 50;
    }
}

internal class StudentFeeStrategy : IFeeStrategy
{
    public decimal Fee(decimal amountInNoks)
    {
        return 0;
    }
}