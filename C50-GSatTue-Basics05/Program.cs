using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Threading.Channels;

namespace C50_GSatTue_Basics05
{
    internal class Program
    {    
        #region Question 3
            //Declare an enum Genre { Fiction, NonFiction, Science }.
            //Add a Genre property to Book, 
            //assign it Genre.Science, and print it.
            public enum Genre
            {
                Fiction,
                NonFiction,
                Science
            }
            #endregion
        #region Question 1
        //Add a private string password = "secret";
        //field to a Book class. Try to print it from Main 
        //(outside the class). What happens, and why?
        public class Book
        {
            private string password = "secret";
           //Question 3
            public string title;
            public string field;
            #region Question 2
            //Add an internal int copiesInStock = 5;
            //field to Book. Print it from Main. Does it compile? 
            //Why?
            internal int copiesInstock = 5;
            #endregion
           
            public Genre Genr { set; get; }
            }
        #endregion

       


            static void Main(string[] args)
            {
                Book book = new Book();
                // Console.WriteLine(book.password);// Q1 compile time error as
                // password is private
                //you can access it only inside the class
                Console.WriteLine(book.copiesInstock);//Q2 it compiles as internal accessable
                                                      //on the same project(assembly)

            //Q3
            book.title = "OS";
            book.field = "Low code";
            Console.WriteLine(book.title +"\n" + book.field);


                book.Genr = Genre.Science;//Q4
            #region Question 5 
            //Using the Genre enum above, print the underlying int value of 
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            Console.WriteLine((int)Genre.Fiction);//Q5
            Console.WriteLine((int)Genre.NonFiction);//Q5
            Console.WriteLine((int)Genre.Science);
            #endregion
            #region Question 6 
            //Given int genreNumber = 1;
            //cast it into a Genre value and print the result.
            Genre gen;
            int genreNumber = 1;
            gen = (Genre)genreNumber;
            Console.WriteLine(gen);
            #endregion
            #region Question 7
            //Given Genre genre = Genre.Fiction;,
            //convert it into a string using ToString() and print it.
            Genre genre = Genre.Fiction;
            Console.WriteLine(genre.ToString());//you can save the result in string variable

            #endregion
            #region Question 8
            //Given string genreText = "Science";,
            //convert it into a Genre value using Enum.Parse() and 
            //print the result.
            string genreText = "Science";
            Genre g1;
            g1 = (Genre)Enum.Parse(typeof(Genre),genreText);
            Console.WriteLine(g1);
            #endregion
            #region Question 9
            //Given string genreText = "Mystery"; (not a valid Genre value),
            //use Enum.TryParse() to 
            //attempt the conversion.Print "Unknown genre" if it fails.

            string genreText2 = "mystrey";
            Console.WriteLine( Enum.TryParse(genreText2, out Genre result) ? result : "Unknown");

            #endregion


        }
    }
    }

