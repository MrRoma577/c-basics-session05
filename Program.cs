using Microsoft.VisualBasic;
using System.Drawing;
using static GNet5_basic_CSharp.Book;

namespace GNet5_basic_CSharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question-1
            // Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?
            Book book = new Book();
            // Console.WriteLine(book.password); 
            // This will cause a compilation error because 'password' is private and cannot be accessed from outside the Book class.
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-2
            // Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why ?
            Book book2 = new Book();
            Console.WriteLine(book2.copiesInStock);
            // there ,s no any compilation error because 'copiesInStock' is internal and can be accessed from the same assembly.
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-3
            // Add a public string Title; field to Book. Set it and print it from Main ? 
            Book book3 = new Book();
            book3.Title = "The Great Gatsby";
            Console.WriteLine(book3.Title);
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-4
            // Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, 
            // assign it Genre.Science, and print it ? 
            Book book4 = new Book();
            book4.genre = Book.Genre.Science;
            Console.WriteLine(book4.genre);
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-5
            // Using the Genre enum above, print the underlying int value of 
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
            Console.WriteLine((int)Book.Genre.Fiction);
            Console.WriteLine((int)Book.Genre.NonFiction);
            Console.WriteLine((int)Book.Genre.Science);
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-6
            // Given int genreNumber = 1;, cast it into a Genre value and print the result ?
            int genreNumber = 1;
            Book.Genre genreValue = (Book.Genre)genreNumber;
            Console.WriteLine(genreValue);
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-7
            // Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it ?
            Genre genre = Genre.Fiction;

            string genreString = genre.ToString();
            Console.WriteLine("Genre: " + genreString);

            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-8
            // Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and 
            // print the result ? 
            Book book5 = new Book();
            string genreText = book5.genreText;
            Book.Genre genreValue2 = (Book.Genre)Enum.Parse(typeof(Book.Genre), genreText);
            Console.WriteLine("Parsed Genre: " + genreValue2);
            #endregion
            Console.WriteLine("-------------------------------------------------------------");
            #region Question-9
            // Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to 
            // attempt the conversion.Print "Unknown genre" if it fails ? 
            string invalidGenreText = "Mystery";
            Book.Genre invalidGenreValue;
            if (Enum.TryParse(invalidGenreText, out invalidGenreValue))
            {
                Console.WriteLine("Parsed Genre: " + invalidGenreValue);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
        

    class Book {

        public string Title;
        private string password = "secret";
        internal int copiesInStock = 5;
        // as field from our class Book //
        public enum Genre { Fiction, NonFiction, Science };
        public Genre genre; 

        public string genreText = "Science";


    }
}
