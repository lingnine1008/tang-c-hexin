namespace Lesson_6_索引器
{
    #region 作业 自定义一个整形数组类 该类中有一个整形数组变量 为它封 装增删查改 的方法
    //我目前真没思路，边看边学吧

    //封装 所以得申明私有的 private
    class IntArray
    { 
        private int[] array;
        private int capacity;
        private int length;
        public IntArray() //构造这个函数对数组进行实例化
        {
            capacity = 5; //初始化
            length = 0;//初始化
            array = new int[capacity];
        
        }
        //增
        public void Add(int value)
        {
            //如果要增加就涉及扩容
            //如果要扩容就要涉及“搬家” 
            //注意扩容时需要清楚知道 什么时候应该扩容 （为了减少垃圾，减少GC频率）
            if (length < capacity)
            {
                array[length] = value;
                ++length;
            }
            else //此时需要扩容
            {
                capacity *= 2;
                int []tempArray = new int[capacity];
                for(int i=0;i<array.Length;i++)
                {
                    tempArray[i] = array[i];
                }
                //再让老的房子地址 指向 新房子地址
                array = tempArray;
                //往后面放
                array[length] = value;
                ++length;
            }


        }

        //删
        public void Remove(int value)  //根据值删除
        {
            //找到 传入值 在哪个位置
            for(int i=0;i<length;i++)
            {
                if (array[i] == value)
                {
                    RemoveAt(i);
                    return;
                }
            }
            Console.WriteLine("没有在数组中找到{0}", value);
        }

        //查改
        public void RemoveAt(int index)  //根据位置删除
        {
            if (index > length-1)
            {
                Console.WriteLine("当前数组只有{0}，你越界了", length);
                return;
            }
            for(int i=index;i<length-1;i++) //倒数第二个就满了，最后一个留出的空位不用遍历，直接删除就行
            {
                array[i] = array[i + 1];
            }

        }


      
        //索引器进行优化 
        public int this[int index]
        {
            get
            {
                if(index >= length|| index <0)
                {
                    Console.WriteLine("越界了");
                    return 0;
                }
               return array[index]; 
            }
            set
            {
                if(index >= length|| index <0)
                {
                    Console.WriteLine("越界");
                }
                array[index] = value;
            }
        }




    }
    #endregion
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("索引器练习题  加油啊我 再怎么也要学完 加油加油");
            IntArray array = new IntArray();
            array.Add(100);
            array.Add(200);
            array.Add(300);
            array.Add(400);
            array.Add(500);
            array.Add(600);
            array.Add(700);
            array.RemoveAt(1);
            array.Remove(200);
            Console.WriteLine(array[1]);
        }
    }
}
