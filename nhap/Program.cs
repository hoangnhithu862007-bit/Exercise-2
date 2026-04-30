Console.Write("Input a string: ");
string str = Console.ReadLine();

if (str.Length > 1)
{
    // Lấy ký tự cuối + phần giữa + ký tự đầu
    string result = str.Substring(str.Length - 1) +
                    str.Substring(1, str.Length - 2) +
                    str.Substring(0, 1);
    Console.WriteLine(result);
}
else
{
    Console.WriteLine(str);

