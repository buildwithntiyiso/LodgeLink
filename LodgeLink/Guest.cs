using System;

namespace LodgeLink
{
    public class Guest
    {
        // Guest properties
        public int GuestId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }

        public DateTime DateRegistered { get; set; }

        // Constructor
        public Guest()
        {
            DateRegistered = DateTime.Now;
        }

        // Returns the guest's full name
        public string GetFullName()
        {
            return FirstName + " " + LastName;
        }
        public string FullName
        {
            get { return FirstName + " " + LastName; }
        }
    }
}