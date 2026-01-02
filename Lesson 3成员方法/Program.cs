namespace Lesson_3成员方法
{
    internal class Program
    {
        //作业1
        class Person
        { 
        public void Speak(string str)
            {
                Console.WriteLine("{0}说{1}", name, word);
            }
        public void Walk(string str)
        { 
            Console.WriteLine("{0}走路",name);
            
        }
        public void Eat(string str)
        {
                Console.WriteLine("{0}吃{1}",name,food);
            
        }
            public string name;
            public string food;
            public string word;

        
        
        
        }


        //作业2

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Person p = new Person();
            p.name = "rain";
            p.food = "饭团";
            p.word = "你好";
            





        }
    }
}
