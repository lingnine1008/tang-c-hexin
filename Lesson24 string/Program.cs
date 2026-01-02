using System.Runtime.InteropServices;

namespace Lesson24_string
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            #region 练习题1
            //请写出string中提供的截取和替换对应的函数名

            //string str = "唐老狮唐老狮";
            //str = str.Substring(1);
            //str = str.Substring(1,1);

            //str = "唐老狮";
            //str = str.Replace("唐老狮","哈哈哈");
            //#endregion


            #region 练习题2
            //请将字符串 1|2|3|4|5|6|7
            //变为       2|3|4|5|6|7|8
            //并输出
            //（使用字符串切割的方法）

            //str = "1|2|3|4|5|6|7";
            //string[] strs = str.Split('|');
            //str = "";
            //for (int i = 0; i < strs.Length; i++)

            //{
            //    str += int.Parse(strs[i])+1;
            //    if(i != strs.Length - 1)
            //    {
            //        str += "|";
            //    }


            //}
            //Console.WriteLine(str);
            #endregion

            #region 练习题3
            //String 和 string  Int32和int Int16和short Int64和long他们的区别是什么？
            // string int short long    没有区别，题目后者是前者的别名



            #endregion


            #region 练习题4
            string str = null;  //没有分配
            str = "123";  //分配一个
            string str2 = str;  //没有分配，指向同样的堆空间
            str2 = "321"; // 新分配一个堆空间
            str2 += "123"; // 再重新分配一个堆空间
                           //请问，上面这段代码，分配了多少个新的堆空间

            //答: 新申明了3个堆空间





            #endregion


            #region 练习题5
            //编写一个函数，将输入的字符串翻转，不要使用中间商，你必须原地修改输入数组。
            //交换过程中不使用额外空间
            //比如： 输入{'h','e','l','l','o'};
            //输出： {'o','l','l','e','h'};

            Console.WriteLine("请输入内容");
            string str3 = Console.ReadLine();
            char[]chars = str3.ToCharArray();//在外面用这个就不会报错了
            for (int i = 0; i < str3.Length/2; i++)
            {

                //交换
                //char temp = str3[i];
                //str3[i] = str3[str3.Length - 1 - i];
                //str3[str3.Length - 1 - i] = temp;
                //这里报错了，因为索引器get没问题，set出问题了

                //char temp = chars[i];
                //chars[i] = chars[chars.Length - i - 1];
                //chars[chars.Length - i - 1] = temp; //这里没问题，但是使用了中间商
                chars[i] = (char)(chars[i] + chars[chars.Length - i - 1]);
                chars[chars.Length - 1 - i] = (char)(chars[i] - chars[chars.Length - i - 1]);
                chars[i] = (char)(chars[i] - chars[chars.Length -i -1]);

            }
            for (int i = 0; i < chars.Length; i++)
            {
                Console.Write(chars[i]);
            
            }
             
            //更方便的打印方式
            str3 = new string(chars);
            Console.WriteLine(str3);


            #endregion
        }
    }
}

#endregion