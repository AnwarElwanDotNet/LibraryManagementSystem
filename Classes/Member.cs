using BookClass;
using System.Text.RegularExpressions;

namespace MemberClass;

class Member
{
    // (Fields / Properties)
    private int _id;
    private string _name = string.Empty;
    private string _email = string.Empty;
    public List<Book> BorrowedBooks;
    private int _maxBorrowLimit;
    public Member(string name, string email, int maxBorrowLimit)
    {
        Name = name;
        Email = email;
        MaxBorrowLimit = maxBorrowLimit;
        BorrowedBooks = new List<Book>();
    }
    public bool IsValidEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }

    public int ID
    {
        get => _id;
        set
        {
            if (value <= 0)
            {
                Console.WriteLine("Please Enter a Valid Number");
                return;
            }
            else
                _id = value;
        }
    }
    public string Name
    {
        get => _name;
        set
        {
            if (value.Length > 50)
            {
                Console.WriteLine("Value must be between 1 and 50 characters.");
                return;
            }
            else
                _name = value;
        }
    }
    public string Email
    {
        get => _email;
        set
        {
            if (IsValidEmail(value))
            {
                _email = value;
                Console.WriteLine("Valid Email ✅");
                return;
            }
            else
            {
                Console.WriteLine("Invalid Email ❌");
                return;
            }
        }
    }
    public int MaxBorrowLimit
    {
        get => _maxBorrowLimit;
        set
        {
            if (value < 1)
            {
                Console.WriteLine("Please Enter a Valid Number");
                return;
            }
            else
                _maxBorrowLimit = value;
        }
    }

    // (Methods)

    public void DisplayInfo()
    {
        Console.WriteLine($@"
Id : {ID}
Name : {Name}
Email : {Email}
MaxBorrowLimit : {MaxBorrowLimit}");
    }
    public bool BorrowBook(Book book)
    {
        if (BorrowedBooks.Count >= MaxBorrowLimit)
        {
            Console.WriteLine("Cannot borrow more books, limit reached.");
            return false;
        }
        if (!book.IsAvailable)
        {
            Console.WriteLine("The book is already borrowed.");
            return false;
        }

        if (BorrowedBooks.Any(b => b.ID == book.ID))
        {
            Console.WriteLine("This book is already in your borrowed list.");
            return false;
        }

        BorrowedBooks.Add(book);
        book.Borrow();

        Console.WriteLine("Book borrowed successfully.");
        return true;

    }

    public bool ReturnBook(Book book)
    {
        bool Exists = false;

        for (int i = 0; i < BorrowedBooks.Count; i++)
        {
            if (book == BorrowedBooks[i])
            {
                Exists = true;
                BorrowedBooks.RemoveAt(i);
                book.Return();
                break;
            }
        }

        if (!Exists)
        {
            Console.WriteLine("You cannot return a book you haven't borrowed.");
            return false;
        }

        Console.WriteLine("The book has been successfully returned.");
        return true;
    }


}
