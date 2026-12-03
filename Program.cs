namespace Assignment04C_
{

    #region question 1
    /*
    public class Book
    {
        private string password = "secret";
    }
    */
    #endregion


    #region question 2
    /*
    public class Book
    {
        internal int copiesInStock = 5;
    }
    */
    #endregion


    #region question 3
    /*
    public class Book
    {
        public string title="C# Programming";
    }
    */
    #endregion


    #region question 4
    /*
    enum Genre
    {
        Fiction, 
        NonFiction,
        Science
    }

     class Book
    {
        public Genre Genre { get; set; }
    }
    */

    #endregion


    #region question 5 & 6 & 7 & 8 & 9
    /*
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }
    */
    #endregion

   
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            /*
            Book book = new Book();
            Console.WriteLine(book.password);
            */

            //password is unreachable because it is private 
            #endregion

            #region question 2
            /*
            Book book = new Book();
            Console.WriteLine(book.copiesInStock);
            */

            // it compiles because internal members are accessible within the same project
            #endregion

            #region question 3
            /*
            Book book = new Book();
            Console.WriteLine(book.title);
            */
            #endregion


            #region question 4
            /*
            Book book = new Book();
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);
            */
            #endregion

            #region question 5
            /*
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
            */
            #endregion

            #region question 6
            /*
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);
            */
            #endregion


            #region question 7
            /*
            Genre genre = Genre.Fiction;
            string genreString = genre.ToString();
            Console.WriteLine(genreString);
            */
            #endregion


            #region question 8
            /*
            string genreText = "Science";
            Genre genre= (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre);
            */
            #endregion



            #region question 9
            /*
            string genreText = "Mystery"; 
            if(Enum.TryParse(genreText,out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            */
            #endregion
        }
    }
}
