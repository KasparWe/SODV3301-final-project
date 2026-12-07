namespace LibraryManagementSystem.Models;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Librarian = "Librarian";
    public const string Member = "Member";
    public const string Staff = Admin + "," + Librarian;

    public static readonly string[] All = { Admin, Librarian, Member };
}
