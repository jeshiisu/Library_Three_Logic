using BookData;
using System;
using System.Collections.Generic;

namespace LibraryThreeLogic
{
    public class BookService
    {
        private readonly BookRepo _bookData = new BookRepo();

        public List<string> GetGenres()
        {
            List<string> genres = new List<string>();

            foreach (Book book in _bookData.GetAllBooks())
            {
                if (!genres.Contains(book.Genre))
                {
                    genres.Add(book.Genre);
                }
            }

            return genres;
        }

        public bool IsExitChoice(string choice, int exitNumber)
        {
            if (int.TryParse(choice, out int number))
            {
                if (number == exitNumber)
                {
                    return true;
                }
            }

            return false;
        }

        public string GetGenreByChoice(string choice)
        {
            List<string> genres = GetGenres();

            if (int.TryParse(choice, out int number))
            {
                if (number >= 1 && number <= genres.Count)
                {
                    return genres[number - 1];
                }
            }

            return "";
        }

        public List<Book> GetBooksByGenre(string genre)
        {
            List<Book> result = new List<Book>();

            if (string.IsNullOrWhiteSpace(genre))
            {
                return result;
            }

            foreach (Book book in _bookData.GetAllBooks())
            {
                if (book.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                {
                    result.Add(book);
                }
            }

            return result;
        }

        public Book? GetBookByChoice(List<Book> books, string bookChoice)
        {
            if (int.TryParse(bookChoice, out int number))
            {
                if (number >= 1 && number <= books.Count)
                {
                    return books[number - 1];
                }
            }

            return null;
        }
    }
}
