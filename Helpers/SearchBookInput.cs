using LibraryClass;

namespace SearchBookInputClass;


static class SearchBookInput
{
    public static void SearchBook(Library library)
    {
        Console.WriteLine("Please Enter a Book Title");
        string title = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Please Enter Valid Title");
            title = Console.ReadLine();
        }

        var matchedBooks = library.books
       .Where(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
       .ToList();

        if (matchedBooks.Any())
        {
            foreach (var b in matchedBooks)
            {
                b.DisplayInfo();
            }
        }
        else
        {
            Console.WriteLine("No book found with this title");
        }
    }
}