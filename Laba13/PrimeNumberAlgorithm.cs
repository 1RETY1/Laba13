namespace Laba13
{
    // Рекурсивная проверка натурального числа на простоту
    internal class PrimeNumberAlgorithm
    {
        private const int FirstDivisor = 2;
        public bool IsPrime(int number)
        {
            return number > 1 && HasNoDivisors(number, FirstDivisor);
        }
        private bool HasNoDivisors(int number, int divisor)
        {
            if (divisor > number / divisor)
            {
                return true;
            }
            if (number % divisor == 0)
            {
                return false;
            }
            return HasNoDivisors(number, divisor + 1);
        }
    }
}