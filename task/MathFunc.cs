using System.Numerics;

namespace task
{
    public static class MathFunc
    {
        public static BigInteger LCM(long a, long b)
        {
            if (a == 0 || b == 0) return 0;
            return ((BigInteger)a * b) / GCD(a, b);
        }
        public static long GCD(long a, long b)
        {
            a = Math.Abs(a);
            b = Math.Abs(b);
            while (b != 0)
            {
                long temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }
    }
}
