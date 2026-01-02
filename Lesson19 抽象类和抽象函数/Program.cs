using System.Security.Cryptography.X509Certificates;

namespace Lesson19_抽象类和抽象函数
{
    #region 练习题1
    //写一个动物抽象类，写三个子类
    //人叫，狗叫，猫叫

    abstract class Animal
    {
        public abstract void Speak();
       

    }

    class Person : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("你好");
        }
        
    }

    class Dog : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("布鲁斯，我们走");
        }
    
    
    }

    class Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("哈吉米");
        }


    }


    #endregion



    #region 同vob作业3,但是用抽象函数优化  
     abstract class Graph
    {
        public abstract float GetLength();

        public abstract float GetArea();

    
    
    }


    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            Animal p = new Person();
            p.Speak();

            Dog d = new Dog();
            d.Speak();

            Animal c = new Cat();
            c.Speak();
        }
    }
}
