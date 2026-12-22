namespace Lesson5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            int[] number = {1,2,3,4,4,5};

            foreach (int i in number) { 
            Console.WriteLine(i);
            }

            int[][] matrix = new int[2][];

            matrix[0] = [1,2,3];
            matrix[1] = [3,4,55,66];
            HashSet<int> set = new HashSet<int>();
            set =  [1, 3, 4, 6, 5 ,6];
            set.Add(4);
            
            Queue<int> queue = new Queue<int>();



        }
    }
}
