namespace String_Character_Count
{
    public class Program
    {
        public static void Main(string[] args) 
        {
            Console.WriteLine("Welcome to the String Character Count Program!");
            Console.WriteLine("Please enter a string:");
            string? name = Console.ReadLine();
            Console.WriteLine($"Enter the character that you want to count in the given string: ");
            char? Character = Console.ReadKey().KeyChar;
            int count = 0;
            if (name!=null)
            {
                foreach (char c in name)
                {
                    if (c == Character)
                    {
                        count++;
                    }
                }
                Console.WriteLine($"\nCharacter: '{Character}' - Count: {count}");

            }

        }

    }

}