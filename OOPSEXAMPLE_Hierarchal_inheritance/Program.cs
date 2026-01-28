using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSEXAMPLE_Hierarchal_inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            branch1 obj = new branch1();
            obj.displaybranch1();

            Console.WriteLine(obj.headofficenum);
            Console.WriteLine(obj.headofficenum);

            branch2 obj1 = new branch2();
            obj1.displaybranch2();
            Console.ReadLine();
        }
    }
}
/*   output
=================
branch1 id is:123
branch1 name is:manikonda
head office details are:
20
location isbanglore
headoffice phno is-6666742
I am testing method
-6666742
-6666742
branch2 id is:124
branch2 name is:madhapur
head office details are:
20
location isbanglore
headoffice phno is-6666742
*/