using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace Lesson_4_构造_析构函数
{
    #region//作业1  基于成员方法的练习题  对人类的构造函数进行重载，用人类创建若干个对象
    class Person
    {
        public string name;
        public float height;
        public int age;
        public string homeAddress;


        //重载：
        //public Person(string name, float height, int age, string homeAddress)  //需要初始化4个就传入4个
        //{ 
        //    //把这四个变量全部初始化
        //    this.name = name;
        //    this.height = height;
        //    this.age = age;
        //    this.homeAddress = homeAddress;
        //}
        public Person(string name, float height, int age, string homeAddress) : this(name, height) //此时就会先调用下面的函数
        {

            this.age = age;
            this.homeAddress = homeAddress;
        }

        public Person(string name, float height) //这里就只初始化两个
        {
            this.name = name;
            this.height = height;

        }

        //public void Speak(string str);
        //{
        //Console.WriteLine("{0}说{1}",name,str);
        //}
    }
        #endregion



     #region 作业2 基于成员变量练习题  对于班级类的构造函数进行重载，用班级类创建若干个对象
        class Class
        { 
            public string name;
            public int capacity;
            public Student[] students;

            public Class(string name, int capacity)
            {
                this.name = name;
                this.capacity = capacity;
                
            }
            public Class(string name, int capacity, Student[] students):this(name,capacity)
            {

                this.students = students;

            }
            
        }
         class Student
         {
            
         }


    #endregion


    #region 作业3 写一个Ticket类  有一个距离变量（在构造对象时赋值，不能为负数），有一个价格特征
    /*有一个方法GetPrice可以读取到价格，并且根据距离distance计算价格price （1元/公里）
     * 0~100公里 不打折
     * 101~200公里 9.5折
     * 201公里~300公里 9折
     * 301公里以上  8折
     * 有一个显示方法 可以显示这张票的信息
     * 例如：100公里100元
     * 
     */
    class Ticket
    {
        public uint distance;
        public float price;

        public Ticket(uint distance)  //这个是构造函数
        {
            this.distance = distance;
            price  = GetPrice();
        }
        public float GetPrice()  //这个只能叫做方法  //这里也可以把public 变成 private
        {
            if (distance >= 300)
            {
                return distance * 0.8f;
            }
            else if (distance >= 201 && distance < 300)
            {
                return distance * 0.9f;
            }
            else if (distance >= 101 && distance <200)
            {
                return distance * 0.95f;
            }
            else
            {
                return distance;
            }
                return 0; //这里变成透明色就代表完全不用这行内容
        }
        public void ShowInfo()
        {
            Console.WriteLine("{0}公里{1}块钱", distance, price);
        }
    }






    #endregion








    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Person p1 = new Person("唐老狮", 177.5f, 18, "成都"); //用的第一个构造函数
            Person p2 = new Person("小伙",184.5f);//用的第二个构造函数
            //Person p3 = new Person("小伙", 184.5f,18);//用的第一个，但是没输完，因为使用了有参构造，所以无参构造会被顶掉，所以报错
            //Person p4 = new Person();  //同理，使用了有参构造，所以无参构造会被顶掉，报错


            Class c1 = new Class("Unity",999999999);

            Student s1 = new Student();
            Student s2 = new Student();
            Class c2 = new Class("C#", 999999999,new Student[] {s1,s2});

            Ticket t = new Ticket(100);
            t.ShowInfo();

        }
    }
}
