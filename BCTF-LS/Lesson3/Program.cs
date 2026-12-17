namespace Lesson3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 
            /*
            bool isValidNumber = int.TryParse(Console.ReadLine(), out int age);


            if (age < 18 && isValidNumber)
            {
                Console.WriteLine("patara xar jer");
            }
            else
            {
                Console.WriteLine("shemodi");
            }
            */
            #endregion


            string gender = Console.ReadLine();


            switch (gender) {
                case "femile": Console.WriteLine("sdadsa");
                    break;
                case "male": Console.WriteLine("ara");
                    break;
                default: Console.WriteLine("transo");
                    break;

            }

            if (gender == "female")
            {
                Console.WriteLine("good girl");
            }
            else if (gender == "male")
            {
                Console.WriteLine("good boy");
            }
            else {
                Console.WriteLine("transi");
            }


            bool isValidAge = int.TryParse(Console.ReadLine(), out int age);

            if (isValidAge && age < 12)
            {
                Console.WriteLine("gadaixade 5 lari");
            }
            else if (isValidAge && age >= 12 && age <= 25)
            {
                Console.WriteLine("studenti ixdis 8 lars");
            }
            else { 
                Console.WriteLine("Shen ixdii 223000 lars");
            }






        }
    }
}
