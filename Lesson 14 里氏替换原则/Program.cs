using System.Security.Cryptography;

namespace Lesson_14_里氏替换原则
{

    #region 作业1
    //is和as的区别
    //is用于判断  类对象判断是不是某一个类型的对象  bool
    //as用于转换  把一个类对象 转换成一个 指定类型的对象  null

    #endregion

    #region 作业2
    //写一个Monster类，它派生出Boss和Goblin两个类
    //boss有技能，小怪有攻击
    //随机生成10个怪 装载在数组中
    //遍历这个数组，调用他们的攻击方法，如果是boss就释放技能

    class Monster
    { 
    
    }

    class Boss: Monster
    {
        public void Skill()
        {
            Console.WriteLine("BOSS技能");
        }
    }

    class Goblin:Monster
    {
        public void Atk()
        {
           Console.WriteLine("哥布林攻击");
        }
    
    }



    #endregion



    #region 练习题三 FPS游戏武器栏模拟
    //写一个玩家类，玩家可以拥有各种武器
    //现在有四种武器，冲锋枪，霰弹枪，手枪，匕首
    //玩家默认拥有匕首
    //请在玩家类中写一个方法，可以拾取不同武器替换自己拥有的枪械

    class Weapon
    { 
    
    }
    class SubmachineGun : Weapon  //冲锋枪
    { 
    
    
    }

    class ShotGun : Weapon  //霰弹枪
    {
    

        
    }

    class Pistol : Weapon  //手枪
    {



    }

    class Dagger : Weapon  //匕首  
    {



    }

    class Player
    {
        private Weapon nowHaveWeapon; //成员变量

        public Player()
        {
            nowHaveWeapon = new Dagger(); //父类装子类
        }

        public void PickUp(Weapon weapon)
        {
            nowHaveWeapon = weapon;
        }
    }






    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Random r = new Random();
            int randomNum;
            Monster[] monsters = new Monster[10];
            for (int i = 0; i < monsters.Length; i++)
            { 
                randomNum = r.Next(1,101);
                if (randomNum < 50)
                {
                    monsters[i] = new Boss();

                }
                else
                {
                    monsters[i] = new Goblin();
                }
            }
            for (int i = 0; i < monsters.Length; i++)
            {
                if (monsters[i] is Boss)
                {
                    (monsters[i] as Boss).Skill();
                }
                else
                {
                    (monsters[i] as Goblin).Atk();
                }
            }

            Player p = new Player();
            
            SubmachineGun s = new SubmachineGun();
            p.PickUp(s);

            ShotGun sg = new ShotGun();


        }

    }

}
