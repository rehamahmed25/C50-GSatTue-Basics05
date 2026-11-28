using System.Drawing;

namespace C50_GSatTue_Basics05
{
    internal class Program
    {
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

      
             Books book = new Books();

            book.Title = " . net ";

            Console.WriteLine(book.Title);
            #endregion


        }
    }
}
