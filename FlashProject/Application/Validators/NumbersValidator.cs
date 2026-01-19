using Application.Interfaces.IValidators;

namespace Application.Validators
{
    public class NumbersValidator : INumbersValidator
    {
        public bool IsValidDecimal(string num)
        {
            decimal number;
            if (decimal.TryParse(num, out number))
                return true;
            else
                return false;
        }
    }
}
