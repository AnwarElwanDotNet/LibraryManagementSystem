namespace BorrowBookInputClass;

using ValidationsClass;
using System.Text.RegularExpressions;
using BookClass;
using MemberClass;
using LibraryClass;

static class BorrowBookInput
{
    public static bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }
    public static (Member, Book) GetBorrowInfoFromUser(Library library)
    {
        Console.WriteLine("Please Enter Your Email?");
        string email = Console.ReadLine();
        while (!IsValidEmail(email))
        {
            Console.WriteLine("Invalid Email ❌, please enter a valid email:");
            email = Console.ReadLine();
        }
        int id = 0;
        while (!Validation.ValidationInteger(out id, "ID"))
        {

        }
        Member member = null;
        foreach (var m in library.members)
        {
            if (m.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                member = m;
                break;
            }
        }
        Book book = null;
        foreach (var b in library.books)
        {
            if (b.ID == id)
            {
                book = b;
                break;
            }
        }
        if (member == null)
        {
            Console.WriteLine("No member found with this email.");
            return (null, null);
        }

        if (book == null)
        {
            Console.WriteLine("No book found with this ID.");
            return (null, null);
        }

        return (member, book);

    }
}