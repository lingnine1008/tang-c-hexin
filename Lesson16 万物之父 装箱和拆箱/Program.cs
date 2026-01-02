namespace Lesson16_万物之父_装箱和拆箱
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            //作业
            //用代码描述装箱拆箱
            int i = 10;
            object obj = i; //装箱
            i = (int)obj; //拆箱

        }
    }
}
