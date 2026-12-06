
using System;
using System.Collections.Generic;
using System.IO;

namespace WinFormsApp1
{
    internal class BookFileManager
    {
        private readonly string filePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Books.dat");

        // Create File
        public void CreateFile()
        {
            using (FileStream file = new FileStream(filePath, FileMode.OpenOrCreate))
            {
            }
        }

        // Read one Book
        private Book ReadBook(BinaryReader reader)
        {
            return new Book
            {
                BookID = reader.ReadInt32(),
                BookName = reader.ReadString(),
                Author = reader.ReadString(),
                Price = reader.ReadDouble()
            };
        }

        // Write one Book
        private void WriteBook(BinaryWriter writer, Book book)
        {
            writer.Write(book.BookID);
            writer.Write(book.BookName);
            writer.Write(book.Author);
            writer.Write(book.Price);
        }

        // Insert Book
        public bool InsertBook(Book book)
        {
            if (BookExists(book.BookID))
            {
                return false;
            }

            using (BinaryWriter writer = new BinaryWriter(File.Open(filePath, FileMode.Append)))
            {
                WriteBook(writer, book);
            }

            return true;
        }

        // Search Book
        public List<Book> SearchBook(string bookName)
        {
            List<Book> foundBooks = new List<Book>();

            if (!File.Exists(filePath))
            {
                return foundBooks;
            }
            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    Book book = ReadBook(reader);

                    if (book.BookName.Equals(bookName, StringComparison.OrdinalIgnoreCase))
                    {
                        foundBooks.Add(book);
                    }
                }
            }
            return foundBooks;
        }

        // Check if Book Exists
        public bool BookExists(int bookID)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }
            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    Book book = ReadBook(reader);
                    if (book.BookID == bookID)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Delete Book
        public bool DeleteBook(int bookID)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            string temporaryFile = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "BooksTemp.dat"
            );

            bool found = false;

            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            using (BinaryWriter writer = new BinaryWriter(File.Create(temporaryFile)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    Book book = ReadBook(reader);

                    if (book.BookID == bookID)
                    {
                        found = true;
                    }
                    else
                    {
                        WriteBook(writer, book);
                    }
                }
            }

            if (found)
            {
                File.Delete(filePath);
                File.Move(temporaryFile, filePath);
            }
            else
            {
                File.Delete(temporaryFile);
            }

            return found;
        }

        // Modify Book
        public bool ModifyBook(int bookID, Book updatedBook)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            string temporaryFile = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "BooksTemp.dat"
            );

            bool found = false;

            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            using (BinaryWriter writer = new BinaryWriter(File.Create(temporaryFile)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    Book book = ReadBook(reader);

                    if (book.BookID == bookID)
                    {
                        book.BookName = updatedBook.BookName;
                        book.Author = updatedBook.Author;
                        book.Price = updatedBook.Price;

                        found = true;
                    }

                    WriteBook(writer, book);
                }
            }

            if (found)
            {
                File.Delete(filePath);
                File.Move(temporaryFile, filePath);
            }
            else
            {
                File.Delete(temporaryFile);
            }

            return found;
        }

        // Get All Books
        public List<Book> GetAllBooks()
        {
            List<Book> books = new List<Book>();

            if (!File.Exists(filePath))
            {
                return books;
            }

            using (BinaryReader reader = new BinaryReader(File.Open(filePath, FileMode.Open)))
            {
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    Book book = ReadBook(reader);
                    books.Add(book);
                }
            }

            return books;
        }
    }
}
