namespace assignmentbasics5
{
    #region question 1
    /**
    internal class Book
    {
        private string password = "secret";

        public bool CheckPassword(string input)
        {
            return input == password;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book b = new Book();
            Console.WriteLine(b.CheckPassword("secret"));   // True
        }
    }
    **/
    #endregion
    #region question 2
    /**
    internal class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book b = new Book();
            Console.WriteLine(b.copiesInStock);
        }
    }
    **/
    #endregion
    #region question 3
    /**
    internal class Book
    {
        private string password = "secret";
        internal int copiesInStock = 5;
        public string Title;
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book b = new Book();
            b.Title = "Clean Code";
            Console.WriteLine(b.Title);
        }
    }
    **/
    #endregion
    #region question 4
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Book
    {
        public string Title;
        public Genre Genre { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Book b = new Book();
            b.Genre = Genre.Science;
            Console.WriteLine(b.Genre);
        }
    }
    **/
    #endregion
    #region question 5
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);
        }
    }
    **/
    #endregion
    #region question 6
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;

            Console.WriteLine(genre);
        }
    }
    **/
    #endregion
    #region question 7
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Genre genre = Genre.Fiction;
            string genreText = genre.ToString();

            Console.WriteLine(genreText);
        }
    }
    **/
    #endregion
    #region question 8
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string genreText = "Science";
            Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);

            Console.WriteLine(genre);
        }
    }
    **/
    #endregion
    #region question 9
    /**
    enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            string genreText = "Mystery";

            if (Enum.TryParse(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
    **/
    #endregion
}