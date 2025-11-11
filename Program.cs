using LibraryClass;
using MemberClass;
using BookClass;
using ValidationsClass;
using BookInputClass;
using MemberInputClass;
using BorrowBookInputClass;
using ReturnBookInputClass;
using SearchBookInputClass;
using DeleteBookInputClass;
using DeleteMemberInputClass;
using ListBorrowedBooksInputClass;
Library library = new Library();

bool Exists = true;
int nChoice = 0;
while (Exists)
{
    Console.WriteLine($@"
Library Management System
1. Add Book
2. Add Member
3. List All Books
4. List All Members
5. Borrow Book
6. Return Book
7. Search Book
8. Remove Book
9. Remove Member
10. List Borrowed Books of a Member
0. Exit
");
    if (!Validation.ValidationInteger(out nChoice, "your choice:"))
    {
        return;
    }

    switch (nChoice)
    {
        case 1:
            Console.Clear();
            Book newBook = BookInput.GetBookFromUser();
            library.AddBook(newBook);
            break;
        case 2:
            Console.Clear();
            Member member = MemberInput.GetMemberFromUser();
            library.AddMember(member);
            break;
        case 3:
            Console.Clear();
            library.ListAllBooks();
            break;
        case 4:
            Console.Clear();
            library.ListAllMembers();
            break;
        case 5:
            Console.Clear();
            var (theMember, theBook) = BorrowBookInput.GetBorrowInfoFromUser(library);
            if (theMember != null && theBook != null)
            {
                library.BorrowBook(theMember, theBook);
            }
            break;
        case 6:
            Console.Clear();
            var (TheMember, TheBook) = ReturnBookInput.GetReturnInfoFromUser(library);
            if (TheMember != null && TheBook != null)
            {
                library.ReturnBook(TheMember, TheBook);
            }
            break;
        case 7:
            Console.Clear();
            SearchBookInput.SearchBook(library);
            break;
        case 8:
            Console.Clear();
            DeleteBookInput.DeleteBook(library);
            break;
        case 9:
            Console.Clear();
            DeleteMemberInput.DeleteMember(library);
            break;
        case 10:
            Console.Clear();
            ListBorrowedBooksInput.ListBorrowedBooks(library);
            break;
        case 0:
            Exists = false;
            break;
    }
}

