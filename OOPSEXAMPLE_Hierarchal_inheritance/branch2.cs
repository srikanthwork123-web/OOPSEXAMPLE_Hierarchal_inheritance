using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSEXAMPLE_Hierarchal_inheritance
{
    internal class branch2:headoffice
    {
        int branchid = 124;
        string branchname = "madhapur";
        internal void displaybranch2()
        {
            Console.WriteLine("branch2 id is:" + branchid);
            Console.WriteLine("branch2 name is:" + branchname);
            Console.WriteLine("head office details are:");
            base.displayheadoffice();
        }
    }
}
