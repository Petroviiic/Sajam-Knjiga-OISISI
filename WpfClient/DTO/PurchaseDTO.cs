using Core.Services;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfClient.DTO
{
    public class PurchaseDTO
    {
        public int PurchaseId { get; set; }
        public int BookId { get; set; }
        public int VisitorId { get; set; }
        public string ISBN { get; set; }
        public string Title { get; set; }
        public double Price { get; set; }
        public DateTime PurchaseDate { get; set; }
        public int Rating { get; set; } 
        public string Comment { get; set; }

        public PurchaseDTO(Purchase p, BookService bookService)
        {
            PurchaseId = p.Id;
            BookId = p.BookId;
            VisitorId = p.VisitorId;
            PurchaseDate = p.PurchaseDate;
            Rating = p.Rating;
            Comment = p.Comment ?? "";

            Book? book = bookService.GetById(p.BookId);
            // Ako knjiga iz nekog razloga ne postoji, prikazujemo placeholder
            ISBN = book?.ISBN ?? "(nepoznato)";
            Title = book?.Title ?? "(nepoznato)";
            Price = book?.Price ?? 0;
        }
    }
}
