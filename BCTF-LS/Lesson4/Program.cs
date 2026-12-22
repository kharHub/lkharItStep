namespace Lesson4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            /*
            #region loops

            for (int i = 0; i < 5; ++i) {
                Console.WriteLine("Luka Magaria");
            }
            #endregion
             */



            for (int i = 1; i<=100; i++) {
                bool isSimple = true;
                for (int j = 2; j < i; j++) {
                    if (i%j == 0) {
                        isSimple = false;
                    } 
                }
                if (isSimple) {
                    Console.WriteLine(i);
                }


            }

            int k = 0;

            while (k<=10) {
                k++;
            }


            bool isVAlid = false;
            do {
                isVAlid = int.TryParse(Console.ReadLine(), out int age);
            } while(!isVAlid);



            string text = "hello";
            foreach (char symbol in text) {

                Console.WriteLine(symbol);

            }


        }
    }
}
