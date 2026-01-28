using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPSEXAMPLE_Hierarchal_inheritance
{
    internal class branch1 : headoffice
    {
        int branchid = 123;
        string branchname = "manikonda";
        
        internal void displaybranch1()
        {
            Console.WriteLine("branch1 id is:" + branchid);
            Console.WriteLine("branch1 name is:" + branchname);
            Console.WriteLine("head office details are:");
            base.displayheadoffice();
            base.testingmethod();//here we are accessing the base class methods.
            Console.WriteLine(base.headofficenum);//here we are accessing the base class variables.
            //Base keyword is used to access the class members(variables&methds) or fileds of the base class within derived class method only.
            //by using base keyword we can call the parent class methods.without creating object.
           
        }
     
   //outside method we can't access base keyword.only inside method only we can access base keyword
    }
}
