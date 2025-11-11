using BookClass;
using LibraryClass;
using MemberClass;

namespace ReturnBookInputClass;


static class ReturnBookInput
{
    public static (Member, Book) GetReturnInfoFromUser(Library library)
    {
        Console.WriteLine("Please Enter Your Name?");
        string name = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Please Enter Valid Name?");
            name = Console.ReadLine();
        }
        Console.WriteLine("Please Enter Book Title?");
        string title = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Please Enter Valid Title?");
            title = Console.ReadLine();
        }
        Member member = library.members
          .FirstOrDefault(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        Book book = library.books
            .FirstOrDefault(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));

        if (member == null)
        {
            Console.WriteLine("No member found with this Name.");
            return (null, null);
        }
        if (book == null)
        {
            Console.WriteLine("No book found with this Title.");
            return (null, null);
        }

        return (member, book);
    }
}