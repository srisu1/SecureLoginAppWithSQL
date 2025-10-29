using System;
using SecureLoginApp.Services;
using SecureLoginApp.Models;

namespace SecureLoginApp {
  class Program {
    static void Main(string[] args) {

      // Initialize services
      UserService userService = new UserService();
      RegisterService registerService = new RegisterService(userService);
      LoginService loginService = new LoginService(userService);

      while (true) {
        Console.WriteLine("---------SECURE LOGIN APP---------");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.WriteLine("3. Exit");
        Console.Write("Choose an option: ");

        string choice = Console.ReadLine();
        Console.WriteLine();

        switch (choice) {
          case "1":
            // Register new user
            registerService.Register();
          
            break;

          case "2":
            // Login user
            User user = loginService.Login();
            if (user != null) {
              // Show dashboard depending on user type
              if (user is AdminUser admin) {
                admin.ShowDashboard(userService.GetAllUsers());
              } else {
                user.ShowDashboard();
              }
            }
            break;

          case "3":
            Console.WriteLine("Exiting application. Goodbye!");
            return;

          default:
            Console.WriteLine("Invalid option! Please try again.");
            break;
        }

        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
        Console.Clear();
      }
    }
  }
}
