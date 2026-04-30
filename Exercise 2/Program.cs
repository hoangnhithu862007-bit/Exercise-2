//1.Print Hello and Name
internal class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hello:");
        Console.WriteLine("Hoang Nhi Thu");

        //2.Sum of two numbers
        int a = 15;
        int b = 20;
        Console.WriteLine("The sum of two numbers is: " + (a + b));

        //3.Divide two numbers
        int c = 10;
        int d = 5;
        Console.WriteLine("The division of two numbers is: " + (c / d));
        //4.Specified Operations Results
        Console.WriteLine(-1 + 4 * 6);
        Console.WriteLine((35 + 5) % 7);
        Console.WriteLine(14 + -4 * 6 / 11);
        Console.WriteLine(2 + 15 / 6 * 1 - 7 % 2);
        //5. Swap Two Numbers
        int x = 5;
        int y = 10;
        int temp = x;
        int temp2 = y;
        Console.WriteLine($" x = {y} and y = {x}");
        //6. Mutiliply Three Numbers
        int g = 2;
        int h = 3;
        int i = 6;
        int result = g * h * i;
        Console.WriteLine("The multiplication of three numbers is: " + result);
        //7. Arithmetic Operations
        int j = 25;
        int k = 4;
        int result1 = j + k;
        int result2 = j - k;
        int result3 = j * k;
        int result4 = j / k;
        int result5 = j % k;
        Console.WriteLine($"{j} + {k} = {result1}");
        Console.WriteLine($"{j} - {k} = {result2}");
        Console.WriteLine($"{j} x {k} = {result3}");
        Console.WriteLine($"{j} / {k} = {result4}");
        Console.WriteLine($"{j} mod {k}= {result5}");
    //8.Mutiplication table
      Console.WriteLine("Enter the number:");
        int t = 5;
        for (int m = 1; m <= 10; m++)
        {
            Console.WriteLine($"{t} x {m} = {t * m}");
        }
    //9.Average of Four Numbers
        int num1 = 10;
        int num2 = 15;
        int num3 = 20;
        int num4 = 30;
        double average = (num1 + num2 + num3 + num4) / 4.0;
        Console.WriteLine("The average of four numbers is: " + average);
    //11.Specified Formula with  Three Numbers
        int p = -5;
        int q = -6;
        int r = -7 ;
        double result6 = (p + q) * r / 2.0;
        Console.WriteLine("The result of the specified formula is: " + result6);
        //10. Print Age Message
        Console.WriteLine("Enter your age:");
        int age = 25;
        Console.WriteLine($" You look older than {age}.");
    //12.Report Number in Rows
    Console.WriteLine("Enter a number:");
        int n = 25;
        Console.WriteLine("{0} {0} {0} {0}:", n );
        Console.WriteLine("{0}{0}{0}{0}:", n );
        Console.WriteLine("{0} {0} {0} {0}:", n );
        Console.WriteLine("{0}{0}{0}{0}:", n );
    //13. Rectangle Pattern with Number
        int z = 5;
        Console.WriteLine($"{z}{z}{z}" );
        Console.WriteLine($"{z} {z}" );
        Console.WriteLine($"{z} {z}" );
        Console.WriteLine($"{z}{z}{z}" );
    //14.Celsius to Kelvin and Fahreheit
        int Celsius = 30;
        Console.WriteLine($"Kelvin = {Celsius + 273}");
        Console.WriteLine($"Fahrenheit = {Celsius * 9 / 5 + 32}");
    //15. Remove Character by Index
        string str = "w3resource";
        Console.WriteLine("Str.Remove(1,1):");
        Console.WriteLine("Str.Remove(9,1):");
        Console.WriteLine("Str.Remove(0,1):");
    //18.Check Posotive and Negative Number
        int l = - 5;
        int j = 25;
        bool result7 = ( l > 0 && j > 0) || (l < 0 && j < 0);
        Console.WriteLine(" Check if both numbers are positive or negative: " + result7);
    //19.Sum or Triple Sum of Intigers
        int e = 5;
        int f = 5;
        int sum = e + f;
        if (e == f)
        {
            Console.WriteLine(sum * 3);
        } else {
            Console.WriteLine(sum );    
        }
    //20. Absoulute Difference or Double It
        int t = 5;
        int s = 10;
        int diff = Math.Abs(s - t);
        if (s > t)
        {
            Console.WriteLine(diff);
        } else {
            Console.WriteLine(diff * 2);
        }
    //21.Check for 20 or sum Equal to 20
        int a = 10;
        int b = 10;
        bool result = (a == 20 || b == 20 || (a + b) == 20);
        Console.WriteLine(result);
    //22. Check Within 20 of 100 or 200
        int n = 25;
        bool result = (Math.Abs(100 - n) <= 20) || (Math.Abs(200 - n) <= 20);
        Console.WriteLine(result);

    //16. Swap Firt and Last Character
        string str = "w3resource";
        char firstChar = str[0];
        char lastChar = str[str.Length - 1];
        string middlePart = str.Substring(1, str.Length - 2);
        string swappedStr = lastChar + middlePart + firstChar;
        Console.WriteLine("Swapped String: " + swappedStr);
    //17.Add First Character to Front and Back
        string str = "w3resource";
        char firstChar = str[0];
        string result = firstChar + str + firstChar;
        Console.WriteLine("Result: " + result);


    }
}
    