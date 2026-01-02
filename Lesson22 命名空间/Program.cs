#region 练习题
    //有两个命名空间，UI（用户界面）和Graph（图表）
    //两个命名空间中都有一个image类
    //请在主函数中实例化两个不同命名空间中的Image对象
namespace UI
{
    class Image
    { 
    
    }

}

namespace Graph
{
    class Image
    { 
    
    }



}





    #endregion
namespace Lesson22_命名空间
{

    
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            UI.Image uiImg = new UI.Image();
            Graph.Image grImge = new Graph.Image();
        }
    }
}
