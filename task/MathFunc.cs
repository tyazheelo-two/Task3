using System.Numerics;

namespace task
{
    public static class MathFunc
    {
        public static BigInteger LCM(BigInteger a, BigInteger b)
        {
            if (a == 0 || b == 0) return 0;
            return (a * b) / GCD(a, b);
        }
        public static BigInteger GCD(BigInteger a, BigInteger b)
        {
            a = BigInteger.Abs(a);
            b = BigInteger.Abs(b);
            while (b != 0)
            {
                BigInteger temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}
