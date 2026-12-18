using System;
using System.Collections.Generic;


namespace BookData
{
   public class BookRepo
    {
        private readonly List<Book> _books = new List<Book>
        {
            new Book

            {
            Title = "Fantastic Beasts and Where to Find Them",
                Author = "J.K. Rowling",
                Genre = "Fantasy",
                YearPublished = 2001,
                Description = "Leading by Newt Scamander, a guide to the magical creatures in the Harry Potter universe."
            },

            new Book
            {
             Title = "City of Bones",
                Author = "Cassandra Clare",
                Genre = "Fantasy",
                YearPublished = 2007,
                Description = "The first book in The Mortal Instruments series, following Clary Fray as she discovers the world of"
            },


            new Book
            {
                Title = "Inkheart",
                Author = "Cornelia Funke",
                Genre = "Fantasy",
                YearPublished = 2003,
                Description = "A young girl discovers that her father has the ability to bring characters from books to life."

             },

            new Book
            {
                Title = "Dune",
                Author = "Frank Herbert",
                Genre = "Science Fiction",
                YearPublished = 1965,
                Description = " Set in the distant future amidst a huge interstellar empire, where a young nobleman becomes embroiled in a complex struggle over a vital spice."

             }, 

            new Book
            {
                Title = "Ender's Game",
                Author = "Orson Scott Card",
                Genre = "Science Fiction",
                YearPublished = 1985,
                Description = " A young boy is trained to become a military leader in a future where Earth is under threat from an alien species."

            },

            new Book
            {
                Title = "The Martian",
                Author = "Andy Weir",
                Genre = "Science Fiction",
                YearPublished = 2011,
                Description = "An astronaut becomes stranded on Mars and must rely on his ingenuity to survive."
            },

            new Book
            {
                Title = "Ready Player One",
                Author = "Ernest Cline",
                Genre = "Science Fiction",
                YearPublished = 2011,
                Description = "In a future where the real world is in decline, players immerse themselves in a virtual reality game called the OASIS."
            },

            new Book
            {
                Title = "Pride and Prejudice",
                Author = "Jane Austen",
                Genre = "Romance",
                YearPublished = 1813,
                Description = "A classic novel that explores the themes of love, reputation, and class in early 19th century England."
            },

            new Book
            {
                Title = "The Notebook",
                Author = "Nicholas Sparks",
                Genre = "Romance",
                YearPublished = 1996,
                Description = "A romantic drama that tells the story of a young couple who fall in love during the early years of World War II."
            },

            new Book
            {
                Title = "Me Before You",
                Author = "Jojo Moyes",
                Genre = "Romance",
                YearPublished = 2012,
                Description = "A heart-wrenching story about a young woman who becomes a caregiver for a man left paralyzed after an accident."
            },

            new Book
            {
                Title = "Outlander",
                Author = "Diana Gabaldon",
                Genre = "Romance/Time Travel",
                YearPublished = 1991,
                Description = "A historical romance that follows a World War II nurse who is transported back in time to 18th century Scotland."
            },

            new Book
            {
                Title = "The Diary of a Young Girl",
                Author = "Anne Frank",
                Genre = "Biography",
                YearPublished = 1947,
                Description = "A firsthand account of the Holocaust through the eyes of a young Jewish girl hiding from the Nazis." 
            },

            new Book
            {
                Title = "Long Walk to Freedom",
                Author = "Nelson Mandela",
                Genre = "Biography",
                YearPublished = 1994,
                Description = "A memoir of Nelson Mandela's life, detailing his struggle against apartheid and his journey to becoming South Africa's first Black president."
            },

            new Book
            {
                Title = "Steve Jobs",
                Author = "Walter Isaacson",
                Genre = "Biography",
                YearPublished = 2011,
                Description = "A comprehensive biography of Steve Jobs, detailing his life and impact on the technology industry."
            },

            new Book
            {
                Title = "Nelson Mandela",
                Author = "Richard Stengel",
                Genre = "Biography",
                YearPublished = 2013,
                Description = "A detailed account of Nelson Mandela's life, focusing on his role in the fight against apartheid and his presidency."

            },
        };

        public List<Book> GetAllBooks()
        {
            return _books;
        }
    }
}
