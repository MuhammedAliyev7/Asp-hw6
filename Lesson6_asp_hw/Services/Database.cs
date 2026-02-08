using Lesson6_asp_hw.Models;

namespace Lesson6_asp_hw.Services;
public static class Database
{
    public static List<User> users = new List<User>()
{
    new User() { Name="Ali",  Surname="Memmedov", Age=22, Email="ali@mail.com", Password="ali123", Phone="+994501112233" },
    new User() { Name="Aysel",     Surname="Quliyeva",   Age=25, Email="aysel@mail.com",   Password="aysel123",     Phone="+994501112234" },
    new User() { Name="Murad",  Surname="Hesenov",Age=28, Email="murad@mail.com", Password="murad123", Phone="+994501112235" },
    new User() { Name="Leyla",    Surname="Kerimova",  Age=21, Email="leyla@mail.com",  Password="leyla123",    Phone="+994501112236" },
    new User() { Name="Orxan",   Surname="Aliyev",  Age=30, Email="orxan@mail.com", Password="orxan123",   Phone="+994501112237" }
};

    public static List<User> GetAllUsers() => users;

    public static void AddUser(User user)
    {
        users.Add(user);
    }

    public static User? FindUser(string email,string password)
    {
        return users.FirstOrDefault(u=>u.Email==email && u.Password==password);
    }
}
