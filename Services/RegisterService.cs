using System;
using SecureLoginApp.Models;
using System.Collections.Generic;

namespace SecureLoginApp.Services{

  public class RegisterService{

    private UserService userservice;

    public RegisterService(UserService service){
      userservice=service;
    }

    //Methods
    public void Register(){
      Console.WriteLine("---------REGISTER----------");

      try{
        
        string username;
        string password;

        //for username
        while(true){

          //get user input

          Console.WriteLine("Enter a user name (Atleast 5 characters)");

          username= Console.ReadLine();
          

          // check if user enters whitespaces and enters without typing

          if(string.IsNullOrWhiteSpace(username) || username.Length <5){
            throw new Exception ("Enter a minimum of 5 characters please.");
          }

          //check if a duplicate username exists

          bool duplicate=false;

          foreach(var user in userservice.GetAllUsers()){
            if (user.username.ToLower()==username.ToLower()){
              duplicate=true;
              break;
            }
          }

          //throw exception if duplicate is found
          if (duplicate){
            throw new Exception("The same username already exists in the system. Please try another");
          }

          break; //break if username was valid




        }

        // for password

        while(true){

          //get user password
          Console.WriteLine("Enter your password (8 characters, Atleast each of number, letter and special characters)");

          password= Console.ReadLine();

          //check valid password if not throw exception

          if(!ValidPassword(password)){
            throw new Exception("Password must have 8 characters and atleast each of number, letter and special character");
          }

          break; //break if password was of valid format 
        }

        //create new user to add to userservice list

        RegularUser newUser= new RegularUser(username,password);
        userservice.GetAllUsers().Add(newUser);
        userservice.AddUser(newUser); 


        Console.WriteLine($"User '{username}' registered successfully!");

       








      }

      catch(Exception ex){

        Console.WriteLine($"Error: {ex.Message}");
        Console.WriteLine("Please try registering again.");
        Register();
      }
    }

    private bool ValidPassword(string password){


      if (string.IsNullOrWhiteSpace(password) || password.Length < 8){
        return false;

      }
                

      bool hasLetter = false;
      bool hasDigit = false;
      bool hasSpecial = false;

      foreach (char c in password){

        if (char.IsLetter(c)){
          hasLetter=true;

        }else if (char.IsDigit(c)){
          hasDigit=true;


        }else{
          hasSpecial=true;

        }
      

    }
    return hasLetter && hasDigit && hasSpecial;

  }
  }

  
}