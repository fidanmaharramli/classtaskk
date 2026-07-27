using System;
using System.Collections.Generic;
using System.Text;

namespace classtaskk
{
    internal class Account
    {
        public void Login(string username, string password)
        {
            if (username == "lorem123" && password == "123456*")
            {
                Console.WriteLine("Giris ugurludur");
            }
            else
            {
                Console.WriteLine("Username ve ya password sehvdir");
            }
        }
    }
}
