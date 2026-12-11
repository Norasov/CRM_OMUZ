namespace Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string Mentor = "Mentor";
    public const string Student = "Student";

    public const string AdminOrManager = "Admin,Manager";
    public const string Staff = "Admin,Manager,Mentor";

    public static readonly string[] All = { Admin, Manager, Mentor, Student };
}
