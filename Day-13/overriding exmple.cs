

using System;
namespace Day_13
{
    class A1
    {
        public virtual void display()
        {
            Console.WriteLine("This is class A1");
        }

    }
    class A2 : A1
    {
        public override void display()
        {
            Console.WriteLine("This is class A2");
        }
    }
    class A3: A2
    {
        public override void display()
        {
            base.display();
        }
    }
}
