namespace ValidationsClass;


public static class Validation
{
    public static bool bIsConverted;
    public static bool ValidationInteger(out int number, string message)
    {
        Console.WriteLine($"Please Enter  {message}");
        bIsConverted = int.TryParse(Console.ReadLine(), out number);
        if (!bIsConverted)
        {
            Console.WriteLine("Please Enter a Valid Number");
            return false;
        }

        return true;
    }
    public static bool ValidationDouble(out double number, string message)
    {
        Console.WriteLine($"Please Enter  {message}");
        bIsConverted = double.TryParse(Console.ReadLine(), out number);
        if (!bIsConverted)
        {
            Console.WriteLine("Please Enter a Valid Number");
            return false;
        }

        return true;
    }

}