namespace HomeTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserService userService = new UserService();

            Console.WriteLine("Enter Id ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Username ");
            string username = Console.ReadLine();

            Console.WriteLine("Enter Email: ");
            string email = Console.ReadLine();

            User user = new User(id, username, email);

            userService.Create(user);

            userService.GetAll();

            Console.WriteLine("Enter Id for deleting:");
            int userIdForDelete = Convert.ToInt32(Console.ReadLine());

            userService.Delete(userIdForDelete);

            userService.GetAll();


            Console.WriteLine("Enter Id for searching:");
            int userId = Convert.ToInt32(Console.ReadLine());
            User user1 = userService.GetById(userId);

            if (user1 != null)
            {
                Console.WriteLine($"{user1.Name} {user1.Email}");
            }
            else
            {
                Console.WriteLine("User not found");
            }
        }
    }
}
