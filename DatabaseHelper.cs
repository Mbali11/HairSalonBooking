using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace schoolEventPlanner
{
    internal static class DatabaseHelper
    {
        private static SQLiteConnection _database;

        // Initialize database and create tables
        public static void Initialize()
        {
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "schoolplanner.db");
            _database = new SQLiteConnection(dbPath);
            _database.CreateTable<User>();
           // _database.CreateTable<Event>();
            _database.CreateTable<Booking>();
        }

        // Add new user
        public static void AddUser(User user)
        {
            _database.Insert(user);
        }

        // Find user for login
        public static User GetUser(string email, string password)
        {
            return _database.Table<User>().FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        
        public static void AddBooking(Booking booking)
        {
            _database.Insert(booking);
        }

        public static User FindUserByEmail(string email)
        {
            return _database.Table<User>().FirstOrDefault(u => u.Email == email);
        }

        public static bool UpdatePassword(string email, string newPassword)
        {
            var user = FindUserByEmail(email);
            if (user != null)
            {
                user.Password = newPassword;
                _database.Update(user);
                return true;
            }
            return false;
        }

        
    }
}
