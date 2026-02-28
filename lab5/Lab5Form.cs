using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab5
{
    public partial class Lab5Form : Form
    {
        public Lab5Form()
        {
            InitializeComponent();
        }

        public class Author
        {
            public int AuthorID { get; set; }
            public string Name { get; set; }
            public virtual ICollection<Book> Books { get; set; }
        }

        public class Book
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public int AuthorID { get; set; }
            public virtual Author Author { get; set; }
        }

        public void AddAuthorWithBook(string authorName, string bookTitle)
        {
            using (var context = new BookstoreContext())
            {
                var author = new Author { Name = authorName };
                var book = new Book { Title = bookTitle, Author = author };
                context.Authors.Add(author);
                context.Books.Add(book);
                context.SaveChanges();
            }
        }
        public List<string> GetBooksWithAuthor()
        {
            using (var context = new BookstoreContext())
            {
                var booksWithAuthors = context.Books
                    .Include(b => b.Author)
                    .Select(b => $"{b.Title} by {b.Author.Name}")
                    .ToList();
                return booksWithAuthors;
            }
        }
        private void btnShowBooks_Click(object sender, EventArgs e)
        {
            var books = GetBooksWithAuthor();
            listBoxBooks.DataSource = books;

        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddAuthorWithBook(txtAuthorName.Text, textBookTitle.Text);
            MessageBox.Show("Book and Author added successfully!");
        }

        private void Lab5Form_Load(object sender, EventArgs e)
        {

        }

        public void UpdateBookAndAuthor(int bookId, string newTitle, string newAuthorName)
        {
            using (var context = new BookstoreContext())
            {
                var book = context.Books.Include(b => b.Author).FirstOrDefault(b => b.BookID == bookId);
                if (book != null)
                {
                    book.Title = newTitle;
                    book.Author.Name = newAuthorName;
                    context.SaveChanges();
                }
            }
        }

        private void btnUpdateBox_Click(object sender, EventArgs e)
        {
            int bookId = int.Parse(txtBookID.Text);
            UpdateBookAndAuthor(bookId, textBookTitle.Text, txtAuthorName.Text);
            MessageBox.Show("Book and Author updated successfully!");
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            using (var context = new BookstoreContext())
            {
                int bookId = int.Parse(txtBookID.Text);
                var book = context.Books.FirstOrDefault(b => b.BookID == bookId);
                if (book != null)
                {
                    context.Books.Remove(book);
                    context.SaveChanges();
                    MessageBox.Show("Book deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Book not found!");
                }
            }
        }

        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            using (var context = new BookstoreContext())
            {
                string searchTerm = txtSearchBox.Text;
                var searchResults = context.Books
                    .Include(b => b.Author)
                    .Where(b => b.Author.Name.Contains(searchTerm))
                    .Select(b => $"{b.Title} by {b.Author.Name}")
                    .ToList();
                listBoxBooks.DataSource = searchResults;
            }
        }
    }
}
