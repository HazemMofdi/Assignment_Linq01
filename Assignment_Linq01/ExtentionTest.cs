using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Linq01
{
    public static class ExtentionTest
    {
        public static int Reverse(this int x)
        {
            int revesedNumber = 0;

            while (x > 0)
            {
                int digit = x % 10;
                revesedNumber = revesedNumber * 10 + digit;
                x = x / 10;
            }

            return revesedNumber;

        }
    }
}
