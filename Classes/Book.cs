namespace BookClass;

class Book
{
    // (Fields / Properties)
    private int _id;
    private string _title = string.Empty;
    private string _author = string.Empty;
    private string _genre = string.Empty;
    private int _publicationYear;
    private string _isbn = string.Empty;
    private bool _isAvailable;
    public Book(int id, string title, string author, string genre, int publicationYear, string isbn)
    {
        _id = id;
        _title = title;
        _author = author;
        _genre = genre;
        _publicationYear = publicationYear;
        _isbn = isbn;
        _isAvailable = true;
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
            {
                _id = value;
            }
        }
    }

    public string Title
    {
        get => _title;
        set
        {
            if (value.Length > 50)
            {
                Console.WriteLine("Value must be between 1 and 50 characters.");
                return;
            }
            else
            {
                _title = value;
            }
        }
    }
    public string Author
    {
        get => _author;
        set
        {
            if (value.Length > 50)
            {
                Console.WriteLine("Value must be between 1 and 50 characters.");
                return;
            }
            else
            {
                _author = value;
            }
        }
    }
    public string Genre
    {
        get => _genre;
        set
        {
            if (value.Length > 50)
            {
                Console.WriteLine("Value must be between 1 and 50 characters.");
                return;
            }
            else
            {
                _genre = value;
            }
        }
    }
    public int PublicationYear
    {
        get => _publicationYear;
        set
        {
            if (value <= 0 || value > DateTime.Now.Year)
            {
                Console.WriteLine("Please Enter a Valid Number");
                return;
            }
            else
                _publicationYear = value;
        }
    }
    public string ISBN
    {
        get => _isbn;
        set
        {
            if (value.Length > 50)
            {
                Console.WriteLine("Value must be between 1 and 50 characters.");
                return;
            }
            else
            {
                _isbn = value;
            }
        }
    }
    public bool IsAvailable
    {
        get => _isAvailable;
    }
    // (Methods)
    public void DisplayInfo()
    {
        Console.WriteLine($@"
Id : {ID}
Title : {Title}
Author : {Author}
Genre : {Genre}
PublicationYear : {PublicationYear}
ISBN : {ISBN}
IsAvailable : {IsAvailable}");
    }
    public void Borrow()
    {
        if (_isAvailable)
        {
            _isAvailable = false;
        }
        else
        {
            Console.WriteLine("The book is already borrowed");
            return;
        }
    }
    public void Return()
    {
        if (!_isAvailable)
        {
            _isAvailable = true;
            Console.WriteLine("The book has been successfully returned.");
            return;
        }
        else
        {
            Console.WriteLine("The book is already available");
            return;
        }

    }

}