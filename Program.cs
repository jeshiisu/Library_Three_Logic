using BookData;
using System;
using System.Collections.Generic;



namespace LibraryThreeLogic
{
    internal class Program
    {
        static BookService bookService = new BookService();

        static void Main(string[] args)
        {
            Console.WriteLine("WELCOME TO YOUR PERSONAL BOOK LIBRARY!");

            string choice = ShowGenreMenu();
            int exitNumber = bookService.GetGenres().Count + 1;

            while (!bookService.IsExitChoice(choice, exitNumber))
            {
                string genre = bookService.GetGenreByChoice(choice);

                if (genre != "")
                {
                    ShowBooks(genre);
                }
                else
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                }

                choice = ShowGenreMenu();
            }

            Console.WriteLine("Goodbye!");
        }

        static string ShowGenreMenu()
        {
            List<string> genres = bookService.GetGenres();

            Console.WriteLine();
            for (int i = 0; i < genres.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {genres[i]}");
            }
            Console.WriteLine($"{genres.Count + 1}. Exit");

            Console.Write("Pick your choice genre: ");
            return Console.ReadLine() ?? "";
        }

        static void ShowBooks(string genre)
        {
            List<Book> books = bookService.GetBooksByGenre(genre);

            Console.WriteLine();
            Console.WriteLine($"{genre} Books:");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i].Title}");
            }
            Console.WriteLine($"{books.Count + 1}. Exit");

            Console.Write("Your Choose Book: ");
            string bookChoice = Console.ReadLine() ?? "";

            if (bookService.IsExitChoice(bookChoice, books.Count + 1))
            {
                Console.WriteLine($"Exiting {genre} Books...");
                return;
            }

            Book? book = bookService.GetBookByChoice(books, bookChoice);

            if (book != null)
            {
                Console.WriteLine();
                Console.WriteLine("Book Information");
                Console.WriteLine("Title: " + book.Title);
                Console.WriteLine("Author: " + book.Author);
                Console.WriteLine("Genre: " + book.Genre);
                Console.WriteLine("Year Published: " + book.YearPublished);
                Console.WriteLine("Description: " + book.Description);
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Invalid choice. Please try again.");
            }
        }
    }
}