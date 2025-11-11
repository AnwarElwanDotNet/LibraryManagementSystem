namespace BookInputClass;

using ValidationsClass;
using BookClass;
static class BookInput
{
    public static Book GetBookFromUser()
    {
        Book book;

        int id = 0;
        while (!Validation.ValidationInteger(out id, "ID"))
        {

        }
        Console.WriteLine("Please Enter Title");
        string title = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(title) || title.Length > 50)
        {
            Console.WriteLine("Please Enter Valid Title?");
            title = Console.ReadLine();
        }
        Console.WriteLine("Please Enter Author");
        string author = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(author) || author.Length > 50)
        {
            Console.WriteLine("Please Enter Valid Author?");
            author = Console.ReadLine();
        }
        Console.WriteLine("Please Enter Genre");
        string genre = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(genre) || genre.Length > 50)
        {
            Console.WriteLine("Please Enter Valid Genre?");
            genre = Console.ReadLine();
        }
        int publicationYear = 0;
        while (!Validation.ValidationInteger(out publicationYear, "publicationYear"))
        {

        }
        Console.WriteLine("Please Enter ISBN");
        string isbn = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(isbn) || isbn.Length > 50)
        {
            Console.WriteLine("Please Enter Valid ISBN?");
            isbn = Console.ReadLine();
        }
        book = new Book(id, title, author, genre, publicationYear, isbn);

        return book;
    }
}