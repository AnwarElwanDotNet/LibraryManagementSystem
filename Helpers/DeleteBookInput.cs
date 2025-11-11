using LibraryClass;

namespace DeleteBookInputClass;

static class DeleteBookInput
{
    public static void DeleteBook(Library library)
    {
        Console.WriteLine("Please Enter a Book Title?");
        string title = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Please Enter Invalid Title");
            title = Console.ReadLine();
        }
        bool Exists = false;
        for (int i = 0; i < library.books.Count; i++)
        {
            if (library.books[i].Title == title)
            {
                if (!library.books[i].IsAvailable)
                {
                    Exists = true;
                    library.books.RemoveAt(i);
                    break;
                }
                else
                {
                    Console.WriteLine("Cannot remove a borrowed book");
                    break;
                }
            }
        }
        if (!Exists)
        {
            Console.WriteLine("No book found with this title");
            return;
        }

    }
}