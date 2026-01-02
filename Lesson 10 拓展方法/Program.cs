namespace Lesson_10_拓展方法
{
    #region 为整形拓展一个求平方的方法
    static class Tools
    {
        public static int Square(this int value)
        {
            return value * value;
        }


        public static void KillSelf(this Player p)
        {
            Console.WriteLine("玩家" + p.name + "自杀");

        }

    }

    #endregion

    #region 写一个玩家类 包含姓名，血量，攻击力，防御力等特征，攻击，移动，受伤等方法
    //为该玩家类拓展一个自杀的方法
    class Player
    {
        public string name;
        public int hp;
        public int atk;
        public int def;
        
        public void Atk(Player otherPlayer)
        {


        }
        public void Move()
        {

        }

        public void Wound(Player otherPlayer)
        {


        }

    
    
    
    }




    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            int i = 10;
            Console.WriteLine(i.Square());

            Player p = new Player();
            p.name = "小红";
            p.KillSelf();
        }

    }
}
