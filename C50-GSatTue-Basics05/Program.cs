using System.Drawing;

namespace C50_GSatTue_Basics05
{
    internal class Program
    {

      internal  enum Genre {
            Fiction, 
            NonFiction,
            Science 
      }

        static void Main(string[] args)
        {


            #region Question 1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?

            //Solution
            //Donot Appear passord because it private access modifier
            //, when i click dot appear 4 methods inheritant


            // Books book = new Books();

            //Console.WriteLine(book.GetHashCode());          //like this



            #endregion

            #region Question 2
            // Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? 
            //Why?

            //Yes , it will compile because it has access modifier internal
            //Books book = new Books();
            //Console.WriteLine(book.copiesInStock);         
            #endregion

            #region Question 3
            //Add a public string Title; field to Book.Set it and print it from Main.


            // Books book = new Books();

            //book.Title = " . net ";

            //Console.WriteLine(book.Title);
            #endregion


            #region Question 4

            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.

            //Books book = new Books();

            //Genre genre = Genre.Science;

            //Console.WriteLine(genre);

            #endregion


            #region Question 5

            // Using the Genre enum above, print the underlying int value of
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int. 

            /* ده حل 
            Genre genre;

            do{
            bool b = int.TryParse(Console.ReadLine(), out int x);

            genre =Enum.IsDefined<Genre>((Genre) x);

            }while(!true);

            int y = (int)genre;

            Console.WriteLine(y);
            */

            #endregion


            #region Question 6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result. 

            //int genreNumber = 1;

            //Genre genre;
            //genre = (Genre)genreNumber;

            //Console.WriteLine(genre);


            #endregion

            #region Question 7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it. 

            //Genre genre = Genre.Fiction;

            //Console.WriteLine(genre.ToString());

            #endregion

            #region Question 9
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.  


            //???i donot know put i will try

            //Genre genre;

            //string genreText = "Science";

            //genre = Enum.Parse<Genre>((genreText));

            //Console.WriteLine(genre);
            #endregion


            #region Question 10

            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion. Print "Unknown genre" if it fails.
            Genre genre;
            string genreText = "Mystery";
            string x = "Unknown genre";
            bool b = Enum.TryParse(genreText, out genre);

            if (b == true)
                Console.WriteLine(b);
            else
                Console.WriteLine(x);
             


            #endregion
        }
    }
}
