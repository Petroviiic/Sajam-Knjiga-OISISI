using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfClient.DTO
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Title { get; set; }
        public double Price { get; set; }
        public int YearPublished { get; set; }
        public string Genre { get; set; }
        // Korisno za UpdateBook i ostale dijaloge
        public int PageNumber { get; set; }
        public int PublisherId { get; set; }
        public  BookDTO(Book book)
        {
            Id = book.Id;
            ISBN = book.ISBN;
            Title = book.Title;
            Price = book.Price;
            YearPublished = book.YearPublished;
            Genre = book.Genre;
            PageNumber = book.PageNumber;
            PublisherId = book.PublisherId;
        }
    }
}
