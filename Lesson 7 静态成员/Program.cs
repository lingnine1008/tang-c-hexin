namespace Lesson_7_静态成员
{
    #region 作业 请用静态成员相关知识呈现
    /*一个类对象，在整个应用程序的生命周期中，有且仅有一个该对象的存在
     * 不能在外部实例化，直接通过该类类名就能够得到唯一的对象
     */

    class Test
    { 
        private  static Test t = new Test(); //静态达成 得到唯一的对象 但是不保险，因为外部Test t =null;就让他被改动了，不安全
        public int testInt = 10;

        public static Test T  //成员属性+静态成员 防止外部改动
        {
            get
            {
                return t;
            }
        }

        private Test()  //用私有达成 不能在外部实例化
        {
            
        
        }
    
    }
    
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine(Test.T.testInt); 
        }
    }
}
