using System;

namespace PartialClassExample
{
    // First part of Person class containing properties
    public partial class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
