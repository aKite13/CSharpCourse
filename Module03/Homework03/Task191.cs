using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace Module03.Homework03;

public class Task191

{
    class User
    {
        private string location;
        private string name = "Suresh Dasari";
        public string Location
        {
            get { return location; }
            set { location = value; }
        }
        public string Name
        {
            get 
            {
                return name.ToUpper();
            }
            set 
            {
                if (value == "Suresh")
                    name = value;
            }
        }
    }
   
      public static void Run()
        {
            User u = new User();

            // set accessor will invoke
            u.Name = "Rohini";

            // set accessor will invoke
            u.Location = "Hyderabad";

            // get accessor will invoke
            Console.WriteLine("Name: " + u.Name);

            // get accessor will invoke
            Console.WriteLine("Location: " + u.Location);

            Console.WriteLine("\nPress Enter Key to Exit...");
            Console.ReadLine();

        }
    }

