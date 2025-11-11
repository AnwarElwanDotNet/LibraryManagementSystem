using BookClass;
using LibraryClass;

namespace ListBorrowedBooksInputClass;


static class ListBorrowedBooksInput
{
    public static void ListBorrowedBooks(Library library)
    {
        Console.WriteLine("Please Enter a Member Name");
        string name = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Please Enter Invalid Name?");
            name = Console.ReadLine();
        }
        var matchedMembers = library.members
          .Where(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
          .ToList();

        if (!matchedMembers.Any())
        {
            Console.WriteLine("No Member found with this Name");
            return;
        }

        foreach (var member in matchedMembers)
        {
            if (member.BorrowedBooks.Count > 0)
            {
                Console.WriteLine($"Borrowed books for {member.Name}:");
                foreach (var book in member.BorrowedBooks)
                {
                    book.DisplayInfo();
                }
            }
            else
            {
                Console.WriteLine($"Member '{member.Name}' has not borrowed any books");
            }
        }
    }
}