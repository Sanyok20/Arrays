namespace Practical
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[5] { 1, 2, 3, 4, 5 };
            int even = 0;
            int odd = 0;
            int unique = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    even += 1;
                }
                else
                    odd += 1;
                bool flag = false;
                for (int j = 0; j < arr.Length; j++)
                {
                    if (i != j && arr[i] == arr[j])
                    {
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                    unique += 1;
            }
            Console.WriteLine("Even : " + even);
            Console.WriteLine("Odd : " + odd);
            Console.WriteLine("Unique : " + unique);

            Console.WriteLine("-----------");

            int[] arr2 = new int[5] { 3, 9, 27, 81, 243 };
            Console.Write("Please enter your parametr : ");
            int p = int.Parse(Console.ReadLine()!);
            int counter = 0;
            for (int i = 0; i < arr2.Length; i++)
            {
                if (arr2[i] < p)
                {
                    counter += 1;
                }
            }
            Console.WriteLine($"{counter} numbers in array less than {p}");

            Console.WriteLine("--------------------------------");
        }
    }
}
