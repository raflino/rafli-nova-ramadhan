using System;

namespace LibraryApp
{
    public class Book
    {
        private string title;   // Data Hiding
        private string author;
        private bool isBorrowed;

        // Constructor
        public Book(string title, string author)
        {
            this.title = title;
            this.author = author;
            this.isBorrowed = false;
        }

        // Encapsulation
        public string Title
        {
            get { return title; }
        }

        public string Author
        {
            get { return author; }
        }

        public bool IsBorrowed
        {
            get { return isBorrowed; }
            set { isBorrowed = value; }
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"[Book] {title} - {author} | Status: {(isBorrowed ? "Borrowed" : "Available")}");
        }
    }
}
