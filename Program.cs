using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semester_test_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("calculate the cheapest way to travel");
            Console.WriteLine("------------------------------------");
            Console.WriteLine();

            Console.Write("Enter the price of the plane ticket (R) :");
            double mPlaneTckt = double.Parse(Console.ReadLine());


            Console.Write("Enter the estimated total flight time (hours) :");
            int iTime = int.Parse(Console.ReadLine());

            Console.WriteLine();

            Console.Write("Enter the distance you will have to drive (km) :");
            double dDst = double.Parse(Console.ReadLine());


            Console.Write("Enter the cost of driving (R) :");
            decimal mDRVcost = decimal.Parse(Console.ReadLine());

            Console.WriteLine();

            Console.WriteLine("How would you like to compare your cost");
            Console.WriteLine("1 - Compare by Cost");
            Console.WriteLine("2 - Compare by Time");
            Console.WriteLine("3 - Show Full Comparison");

            Console.Write("Enter your choice (1/2/3) : ");
            int iChoice = int.Parse(Console.ReadLine());

            Console.WriteLine();

            //Processing

            decimal mDrvCost = mDRVcost * (decimal)dDst;

            double dDRVTIME = dDst / 60;
            string sMsggg = "\n";

            if (mPlaneTckt<0&&iTime<0&&dDst<0&&mDRVcost<0)
            {
                sMsggg+="All input values must be positive.Application will terminate";
            }
            else
            {
               

                switch (iChoice)
                {

                    case 1:sMsggg += "Flying will be:" + mPlaneTckt.ToString() + "Driving will cost you" + mDRVcost.ToString("C");
                        break;
                    case 2:
                        if (dDRVTIME<iTime)
                        {
                            sMsggg += "Driving will be faster by" + (dDRVTIME - iTime) + "Hours";
                        }
                        else
                        {
                            sMsggg += "Driving will be faster by" + (dDRVTIME - iTime).ToString("0") + "Hours";
                        }

                            break;
                    case 3:
                        sMsggg += "Flying will be:" + mPlaneTckt.ToString() + "Driving will cost you" + mDRVcost.ToString("C");
                        if (mDRVcost>0)
                        {

                        }
                        else if (mPlaneTckt>0)
                        {
                            sMsggg += "Flying will be:" + mPlaneTckt.ToString() + "Driving will cost you" + mDRVcost.ToString("C");
                        }
                        else
                        {
                            sMsggg += "The options will exactly the same";
                        }
                            ;
                        break;
                    default:sMsggg += "Invalid choice.Please run the program again";
                        break;
                    
                   

                }
            }


            Console.WriteLine(sMsggg);
            Console.WriteLine("Press any key to Exit...");
            Console.ReadKey();



        }
    }
}
