using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConstractOverload
{
    class Overload
    {
        string WashingMachineName;
        int kgs;
        string type;
        ulong idno;
        public Overload()
        {
            WashingMachineName = "LG";
            kgs = 7;
            type = "Frond load";
            idno = 12345567;
        }
            public void Details()
            {
            Console.WriteLine("Machine name is " + WashingMachineName);
            Console.WriteLine("Kgs is " + kgs);
            Console.WriteLine("Type is " + type);
            Console.WriteLine("Id no is " + idno);
            }
        public Overload(string wm,int k,string t,ulong a)
        {
            WashingMachineName = wm;
            kgs = k;
            type = t;
            idno = a;
        }
        public void Display()
        {
            Console.WriteLine("Machine name is " + WashingMachineName);
            Console.WriteLine("Kgs is " + kgs);
            Console.WriteLine("Type is " + type);
            Console.WriteLine("Id no is " + idno);

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Overload obj = new Overload();
            obj.Details();
            Overload objs = new Overload("IFB", 8, "TOP load", 7687387);
            objs.Display();

        }
    }
}
