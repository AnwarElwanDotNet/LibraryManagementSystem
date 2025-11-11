using BookClass;
using LibraryClass;

namespace DeleteMemberInputClass;


static class DeleteMemberInput
{
    public static void DeleteMember(Library library)
    {
        Console.WriteLine("Please Enter Member Name?");
        string name = Console.ReadLine();
        while (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Please Enter Invalid Name?");
            name = Console.ReadLine();
        }
        var matchedMembers = library.members
        .Where(m => m.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
        .ToList();

        if (matchedMembers.Count == 0)
        {
            Console.WriteLine("No Member found with this Name");
            return;
        }

        foreach (var member in matchedMembers)
        {
            if (member.BorrowedBooks.Count == 0)
            {
                library.members.Remove(member);
                Console.WriteLine($"Member '{member.Name}' removed successfully");
            }
            else
            {
                Console.WriteLine($"Cannot remove member '{member.Name}' with borrowed books");
            }
        }
    }
}