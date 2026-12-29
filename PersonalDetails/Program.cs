namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            string name = "Sambriddhi Baral";
            string address = "pokhara";
            string contactNumber = "+977 98789393773";
            string email = "baralsambriddhi@gamil.com";
            string college = "informatices";
            string course = "it";
            int yearOfStudy = 3;

            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"Contact Number: {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year of Study : {yearOfStudy}");

            MotivationalQuote quote = new MotivationalQuote("Believe you can and you're halfway there.");
            quote.PrintQuote();
        }
    }
}
