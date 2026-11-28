namespace C50_GSatTue_Basics05
{
    internal class Program
    {
        #region Question 1
        //Add a private string password = "secret";
        //field to a Book class. Try to print it from Main 
        //(outside the class). What happens, and why?
        public class Book
        {
            private string password = "secret";
        }
        #endregion


        static void Main(string[] args)
        {
            Book book = new Book();
           // Console.WriteLine(book.password);// compile time error as password is private
                                             //you can access it only inside the class

        }
    }
}
