using System.Reflection.Metadata.Ecma335;

namespace Calculation
{
    public class Interest
    {
        public Interest()
        {

        }

        public double SimpleInterest(double principal, double reinterest, int year)
        {
            double simpleint = (principal * reinterest * year) / 100;
                return simpleint;
        }



    }
}
