namespace Lesson6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            List<int> list = new List<int>();

            list.Add(1);
            for (int i = 0; i<list.Count; i++) {
                Console.WriteLine(list[i]);
            }
             
        }
    }
}
