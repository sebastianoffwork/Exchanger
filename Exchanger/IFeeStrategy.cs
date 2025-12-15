namespace Exchanger;

internal interface IFeeStrategy
{
    decimal Fee(decimal amountInNoks);
}
