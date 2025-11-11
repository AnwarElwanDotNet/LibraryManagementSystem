using MemberClass;
using System.Text.RegularExpressions;
namespace MemberInputClass;

using ValidationsClass;
static class MemberInput
{
    public static bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }
    public static Member GetMemberFromUser()
    {
        Member member;
        Console.WriteLine("Please Enter Your Name?");
        string name = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(name) || name.Length > 50)
        {
            Console.WriteLine("Please Enter Valid Name?");
            name = Console.ReadLine();
        }
        Console.WriteLine("Please Enter Your Email");
        string email = Console.ReadLine();
        while (!IsValidEmail(email))
        {
            Console.WriteLine("Invalid Email ❌, please enter a valid email:");
            email = Console.ReadLine();
        }
        int maxBorrowLimit = 0;
        while (!Validation.ValidationInteger(out maxBorrowLimit, "MaxBorrowLimit"))
        {

        }
        member = new Member(name, email, maxBorrowLimit);
        return member;

    }
}
