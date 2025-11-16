using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace Lesson1.Models
{
    public class Library
    {
        public Book[] Books =new Book[0];
        public void AddBook(Book book)
        {
            Array.Resize(ref Books, Books.Length + 1);
            Books[Books.Length - 1] = book;
        }
        public void ShowAllBooks()
        {
            if(Books.Length==0)
            {
                Console.WriteLine("kitab yoxdur");
            }
            else
            {
                foreach(var book in Books)
                {
                    book.Show();
                }
            }
        }
        public Book[] GetFilteredBooks(int minPrice,int maxPrice)
        {
            Book[] filteredBooks = new Book[0];
            foreach(var book in Books)
            {
                if(book.Price>=minPrice && book.Price<=maxPrice)
                {
                    Array.Resize(ref filteredBooks, filteredBooks.Length + 1);
                    filteredBooks[filteredBooks.Length - 1] = book;
                }
            }
            return filteredBooks;
        }
      
    }
}
