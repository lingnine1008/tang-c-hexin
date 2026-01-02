namespace Lesson_5_成员属性
{
    class Student
    {
        private int age;
        private int cSharp;
        private int unity;
        private string sex;
        public string Name
        {
            get;
            set;    
        }
        public string Sex
        {
            get
            {
                return sex;
            
            }
            set
            {
                if (value != "男" && value != "女")
                {
                    sex = "不男不女";
                }
                else
                {
                    sex = value;
                }            
            
            }
        
        }

        public int Age
        {
            get
            {
                return age;
            }
            set
            {
                if (value < 0)
                {
                    age = 0;
                }
                else if (value > 150)
                {
                    age = 150;
                }
                else
                { 
                    age = value;
                }
            
            }
        }

        public int Csharp
        {
            get
            {
                return cSharp;
            }   
            set
            {
                if (value < 0)
                {
                    cSharp = 0;
                }
                else if (value > 100)
                {
                    cSharp = 100;
                }
                else
                {
                    cSharp = value;
                }

            }

        }

        public int Unity
        {
            get
            {
                return unity;
            }
            set
            {
                if (value < 0)
                {
                    unity = 0;
                }
                else if (value > 100)
                {
                    unity = 100;
                }
                else
                {
                    unity = value;
                }

            }
        }

        public void SayHello()
        {

            Console.WriteLine("我叫{0}，今年{1}岁了，是{2}同学",Name,Age,Sex);
        }

        public void Showinfo()
        {
            int sum = Csharp + Unity;
            float avg = sum / 2f;
            Console.WriteLine("总分{0}，平均分{1}",sum,avg);

        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Student s1 = new Student();
            s1.Name = "唐老狮";
            s1.Age = 160;
            s1.Unity = 150;
            s1.Csharp = 150;
            //s1.Sex = "超人";
            s1.SayHello();
            s1.Showinfo();



        }
    }
}
