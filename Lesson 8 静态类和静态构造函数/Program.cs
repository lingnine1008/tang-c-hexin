
namespace Lesson_8_静态类和静态构造函数
{
    #region  写一个用于数学计算的静态类
    //该类中提供计算圆面积，圆周长，矩形面积，矩形周长，取一个数的绝对值等方法

    static class MathTool
    {
        public static float PI = 3.14f; //静态量 保持不变
        public static float CalcCircularArea(float r) //静态方法
        { 
            return  PI* r * r;
        }

        public static float CalcCircularLength(float r)
        { 
            return 2*PI*r;
        }

        public static float CalcRectArea(float w,float h)
        {
            return w* h;
        }

        public static float CalcRectLength(float w,float h)
        {
            return 2 * w + 2 * h;

        }

        public static float GetABS(float value)  //ABS 指的是绝对值缩写
        {
            if(value < 0)
            {
                return -value;
            }
            return value;
        }
    }

    #endregion


    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Console.WriteLine(MathTool.GetABS(-7));
            Console.WriteLine(MathTool.CalcRectLength(2, 3));

        }
    }
}
