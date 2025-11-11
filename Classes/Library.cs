using BookClass;
using MemberClass;

namespace LibraryClass;

class Library
{
    // Start Lists
    public List<Book> books;
    public List<Member> members;
    public Library()
    {
        books = new List<Book>();
        members = new List<Member>();
    }

    // Start Methods
    public void AddBook(Book book)
    {

        foreach (Book item in books)
        {
            if (item.ID == book.ID)
            {
                Console.WriteLine("Book already exists");
                return;
            }
        }

        books.Add(book);
        Console.WriteLine("Book added successfully");

    }

    public bool AddMember(Member member)
    {
        foreach (Member item in members)
        {
            if (item.Email == member.Email)
            {
                Console.WriteLine("Email already exists");
                return false;
            }
        }

        members.Add(member);
        Console.WriteLine("Member added successfully");
        return true;
    }

    public void ListAllBooks()
    {
        if (books.Count < 1)
        {
            Console.WriteLine("No books available.");
            return;
        }

        foreach (Book book in books)
        {
            book.DisplayInfo();
        }
    }
    public void ListAllMembers()
    {
        if (members.Count < 1)
        {
            Console.WriteLine("No members available.");
            return;
        }

        foreach (Member member in members)
        {
            member.DisplayInfo();
        }
    }

    public bool BorrowBook(Member member, Book book)
    {
        if (member.BorrowedBooks.Count >= member.MaxBorrowLimit)
        {
            Console.WriteLine("Cannot borrow more books, limit reached.");
            return false;
        }

        if (!book.IsAvailable)
        {
            Console.WriteLine("The book is already borrowed.");
            return false;
        }

        foreach (Book item in member.BorrowedBooks)
        {

            if (item.ID == book.ID)
            {
                Console.WriteLine("This book is already in your borrowed list.");
                return false;
            }
        }

        member.BorrowedBooks.Add(book);
        book.Borrow();
        Console.WriteLine("Book borrowed successfully.");
        return true;

    }
    public bool ReturnBook(Member member, Book book)
    {
        bool Exists = false;
        for (int i = 0; i < member.BorrowedBooks.Count; i++)
        {
            if (book == member.BorrowedBooks[i])
            {
                Exists = true;
                member.BorrowedBooks.RemoveAt(i);
                break;
            }
        }

        if (!Exists)
        {
            Console.WriteLine("You cannot return a book you haven't borrowed");
            return false;
        }

        book.Return();
        Console.WriteLine("The book has been successfully returned");
        return true;
    }
    public List<Book> SearchBookByTitle(string title)
    {
        var book = books.Where(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!book.Any())
        {
            Console.WriteLine("No book found with this title");
        }

        return book;
    }
    public List<Book> SearchBookByAuthor(string author)
    {
        var book = books.Where(b => b.Author.Equals(author, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!book.Any())
        {
            Console.WriteLine("No book found with this author");
        }

        return book;
    }

    public List<Book> SearchBookByGenre(string genre)
    {
        var book = books.Where(b => b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!book.Any())
        {
            Console.WriteLine("No book found with this Genre");
        }

        return book;
    }

    public List<Book> SearchBookByISBN(string isbn)
    {
        var book = books.Where(b => b.ISBN.Equals(isbn, StringComparison.OrdinalIgnoreCase)).ToList();
        if (!book.Any())
        {
            Console.WriteLine("No book found with this ISBN");
        }

        return book;
    }
    public void RemoveBook(int id)
    {
        bool Exists = false;
        for (int i = 0; i < books.Count; i++)
        {
            if (books[i].ID == id)
            {
                Exists = true;
                books.RemoveAt(i);
                Console.WriteLine("Remove Book Success");
                break;
            }
        }

        if (!Exists)
        {
            Console.WriteLine("No book found with this Id");
            return;
        }
    }

    public void RemoveMember(string email)
    {
        bool Exists = false;
        for (int i = 0; i < members.Count; i++)
        {
            if (members[i].Email.Equals(email, StringComparison.OrdinalIgnoreCase))
            {
                Exists = true;
                members.RemoveAt(i);
                Console.WriteLine("Remove member Success");
                break;
            }
        }

        if (!Exists)
        {
            Console.WriteLine("No member found with this email");
            return;
        }
    }

    public void ListBorrowedBooks(Member member)
    {
        if (member.BorrowedBooks.Count == 0)
        {
            Console.WriteLine("No borrowed books for this member");
            return;
        }

        foreach (Book item in member.BorrowedBooks)
        {
            item.DisplayInfo();
        }
    }
}

