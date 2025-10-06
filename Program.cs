namespace povtor1;

class Program
{
    static void Main(string[] args)
    {
        //task1
        //    int[] n = { 5, 3, 6, 7, 8 };
        //    int min = n[0];
        //    for(int i = 0; i < n.Length; i++)
        //    {
        //        if (n[i] < min)
        //            min = n[i];

        //    }
        //    Console.WriteLine(min);


        //task2
        //int[] n = { 20, 30, 4, 5, 6 };
        //int sum = 0;
        //for(int i = 0; i < n.Length; i++)
        //{
        //    sum += n[i];
        //}
        //Console.WriteLine(sum);

        //task3
        //string[] n = { "salam", "hello", "ayla" };
        //for(int i = 0; i < n.Length; i++)
        //{
        //    if (n[i].Length>4)
        //    {
        //        Console.WriteLine(n[i]);
        //    }
        //}

        //task4
        //int[] n = { 5, 9, 12, 11 };
        //for(int i = 0; i < n.Length; i++)
        //{
        //    for(int j = 0; j < n.Length; j++)
        //    {
        //        if (n[i] % j == 0)
        //        {
        //            Console.WriteLine(n[i]);
        //        }
        //    }
        //}

        //task5
        //int[] n = { 1, 2, 3, 5, 4, 6, 8, 9, 10 };
        //int a = 55;
        //int sum = 0;
        //for(int i = 0; i < n.Length; i++)
        //{
        //    sum+=n[i];
        //}
        //Console.WriteLine(a - sum);

        //task6
        //int sum = 0;
        //for(int i = 0; i < 100; i++)
        //{
        //    if (i % 2 == 0) ;
        //    sum += i;
        //}
        //Console.WriteLine(sum);

        //task7
        //int n= 25;
        //if (n < 2)
        //    Console.WriteLine("ne to,ne drugoe");
        //else
        //{
        //    for(int i = 0; i < n; i++)
        //    {
        //        if (i % n == 0)

        //            Console.WriteLine("sostovnoe");
        //        else
        //            Console.WriteLine("ne");
        //        break;

        //    }
        //}

        //task8
        //int n= 934;
        //while (n!=0)
        //{
        //    int a = n % 10;
        //    Console.WriteLine(a);
        //    n = n / 10;
        //}

        //task9
        //int n = 8;
        //if (n % 2 == 1)
        //{
        //    Console.WriteLine("da");
        //}
        //else
        //{
        //    while (n % 2 == 0)
        //    {
        //        n = n / 2;
        //    }
        //    if (n == 1)
        //        Console.WriteLine("da");
        //    else
        //        Console.WriteLine("ne");
        //}

        //task10
        //int a= 4;
        //int b = 3;
        //int c = 5;
        //if ((a * a) + (b * b) == (c * c))
        //    Console.WriteLine("yavlyaetsa");
        //else
        //    Console.WriteLine("ne");


        ////task11
        //string[] s = { "salam", "Market" };
        //int n = s.Length;
        //if (n % 2 == 1)
        //    Console.WriteLine(s[n / 2]);
        //else
        //    Console.WriteLine(s[n / 2 - 1].ToString() + s[n / 2].ToString());

        //task12
        int[] n = new int[2];
        int a = 10;
        int[] newN = new int[n.Length + 1];
        for(int i = 0; i < n.Length; i++)
        {
            newN[i] = n[i];
        }
        newN[newN.Length - 1] = a;
        for(int)

    }
}

