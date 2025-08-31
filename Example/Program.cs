using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Example
{
    //abstract example
    abstract class AbstractClass
    {
        public abstract void AbstractMethod();
    }
    class ConcreteClass : AbstractClass
    {
        public override void AbstractMethod()
        {
            Console.WriteLine("Abstract method implemented.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            AbstractClass obj = new ConcreteClass();
            obj.AbstractMethod();
        }
    }
}
