namespace Lesson_13_继承的基本概念
{
    #region 写一个人类，人类中有姓名，年龄属性，有说话行为
    //战士类继承人类，有攻击行为
    class Person
    { 
    public string Name
        {
            get;
            set;

        }
        public int Age
        {
            get;
            set;
        
        }
        public void Speak(string str)
        { 
            Console.WriteLine(str);
        }
    
    }
    class Warrior : Person 
    {
        public void Atk(Warrior otherWarrior)
        {
            Console.WriteLine("{0}打了{1}",Name,otherWarrior.Name);
            Console.WriteLine();
        }
    
    }




    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");



            Warrior w1 = new Warrior();
            w1.Name = "唐老狮";
            Warrior w2 = new Warrior();
            w2.Name = "奥特曼";
            w1.Atk(w2);


        }
    }
}
