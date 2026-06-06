using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_5
{
    internal class Book : Item
    {
        private long isbn_number;
        private string author;

        public Book()
        {
            isbn_number = 0;
            author = "";
        }

        public Book(string t, long number, string a) : base(t)
        {
            isbn_number = number;
            author = a;
        }

        public long getISBN()
        {
            return isbn_number;
        }

        public void setISBN(long number)
        {
            isbn_number = number;
        }

        public string getAuthor()
        {
            return author;
        }

        public void setAuthor(string a)
        {
            author = a;
        }

        public override string getListing()
        {
            return "Book Name - " + getTitle() + "\nAuthor - " + getAuthor() + "\nISBN# - " + isbn_number;
        }
    }
}
