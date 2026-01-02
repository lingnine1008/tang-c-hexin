namespace Lesson_17_密封类
{
    #region 综合练习题
    /*定义一个载具类
     * 有速度，最大速度，可乘人数，司机和乘客等
     * 有上车，下车，行驶，车祸等方法
     * 用载具类声明一个对象，并将若干人装载上车
     * 
     */
    class Person
    {

    }

    class Driver:Person
    {



    }

    class Passenger : Person
    {
         


    }


    class Car
    {
        public int speed;
        public int maxSpeed;
        public int num; //当前人数

        public Person[] persons; 

        public Car(int speed, int maxSpeed, int num)
        {
            this.speed = speed;
            this.maxSpeed = maxSpeed;
            this.num = 0;
            persons = new Person[num]; 
        }

        public void GetIn(Person p )
        {
            if(num >= persons.Length)
            {
                Console.WriteLine("满载");
                return;
            }
            persons[num] = p;
            ++num;
             
        }

        public void GetOff(Person p)
        {
            for(int i = 0; i < persons.Length; i++)
            {
                //通过遍历，找数组里面有没有p这个人，如果没有那就是不在车上
                if (persons[i] == null)
                {
                    break;
                }
                if (persons[i] == p)
                {
                    //移动位置  (这里就像冒泡排序，但是有差别，外for是来找p的)
                    for(int j = i; j<persons.Length -1;j++)
                    {//注意这里是j=i 让这个人下车 之后让后面的人往前面补位，这样让空位置永远是最后一个
                        persons[j] = persons[j+1];
                    }
                    //最后一个位置清空下车
                    persons[num - 1] = null;
                    --num;
                    break;
                }

            }

        }

        public void Move()
        {

        }

        public void Boom()
        {

        }


    }





    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Car c = new Car(10, 20, 20);
            Driver d = new Driver();
            c.GetIn(d);

            Passenger p = new Passenger();
            c.GetIn(p);
            Passenger p2 = new Passenger();
            c.GetIn(p2);
            Passenger p3 = new Passenger();
            c.GetIn(p3);

            c.GetOff(p2);

        }
    }
}
