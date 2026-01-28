using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSEXAMPLE_Hierarchal_inheritance
{
    internal class headoffice  //parentclass or base class or super class
    {
        public  string headlocation = "banglore";
        public long headofficenum = 080 - 6666822;
        internal void displayheadoffice()
        {
            int a = 10 + 10;
            Console.WriteLine(a);
            Console.WriteLine("location is" + headlocation);
            Console.WriteLine("headoffice phno is" + headofficenum);
        }
        public void testingmethod()
        {
            Console.WriteLine("I am testing method");
        }
    }
}
