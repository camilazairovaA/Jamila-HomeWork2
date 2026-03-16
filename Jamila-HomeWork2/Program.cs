//1.1. Ref and Out Parameters in C#
//class Camila
//{
//    static void Items(ref int[] arr, int value)
//    {
//        for (int i = 0; i < arr.Length; i++)
//        {
//            arr[i] = arr[i] + value;
//        }
//    }

//    static void Print(int[] arr)
//    {
//        foreach (int element in arr)
//        {
//            Console.Write(element + " ");
//        }
//        Console.WriteLine();
//    }

//    static void Main()
//    {
//        int[] numbers = { 2, 5, 10, 20, 30 };

//        Console.WriteLine("Metoddan evvel:");
//        Print(numbers);

//        Items(ref numbers, 5);

//        Console.WriteLine("Metoddan sonra:");
//        Print(numbers);
//    }
//}







//1.2
//class Camila
//{
//    static void Withdraw(ref double balance, double amount)
//    {
//        if (balance >= amount)
//        {
//            balance = balance - amount;
//        }
//        else
//        {
//            Console.WriteLine("Not enough balance");
//        }
//    }

//    static void Main()
//    {
//        double balance = 75000000;
//        Console.WriteLine("Balance before: " + balance);
//        Withdraw(ref balance, 23500000);
//        Console.WriteLine("Balance after: " + balance);
//    }
//}





//1.3. Ref and Out Parameters in C# - Find the smallest and biggest elements in an array
//class Camila
//{
//    static void FindLimits(int[] arr, out int smallest, out int biggest)
//    {
//        smallest = arr[0];
//        biggest = arr[0];

//        for (int i = 0; i < arr.Length; i++)
//        {
//            if (arr[i] < smallest)
//            {
//                smallest = arr[i];
//            }

//            if (arr[i] > biggest)
//            {
//                biggest = arr[i];
//            }
//        }
//    }
//    static void Main()
//    {
//        int[] numbers = { 12, 4, 18, 3, 10 };
//        int min;
//        int max;

//        FindLimits(numbers, out min, out max);
//        Console.WriteLine("Minimum: " + min);
//        Console.WriteLine("Maximum: " + max);
//    }
//}






//1.4
//class Camila
//{
//    static bool CheckNumber(ref int value, out bool even)
//    {
//        value = value + value;

//        if (value % 2 == 0)
//        {
//            even = true;
//        }
//        else
//        {
//            even = false;
//        }

//        return even;
//    }
//    static void Main()
//    {
//        int value = 7;
//        bool even;

//        CheckNumber(ref value, out even);

//        Console.WriteLine("New number: " + value);
//        Console.WriteLine("Is even: " + even);
//    }
//}





//2.1

//class Camila
//{
//    public string Name;
//    public double Price;

//    public void ShowInfo()
//    {
//        Console.WriteLine("Name: " + Name);
//        Console.WriteLine("Price: " + Price);
//    }
//}

//class Book : Product
//{
//    public string Author;

//    public new void ShowInfo()
//    {
//        Console.WriteLine("Name: " + Name);
//        Console.WriteLine("Price: " + Price);
//        Console.WriteLine("Author: " + Author);
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        book.Name = "Neuroscience Basics";
//        book.Price = 1800;
//        book.Author = "Jamila Zairova";

//        book.ShowInfo();
//    }
//}