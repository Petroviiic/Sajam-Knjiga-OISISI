using Core.DAO;
using Core.Interfaces;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Services
{
    public class VisitorService
    {
        private readonly VisitorDAO visitorDAO;
        private readonly PurchaseDAO purchaseDAO;
        private readonly BookDAO bookDAO;
        private readonly AddressDAO addressDAO; 
        private readonly WishlistDAO wishlistDAO;
        private readonly AuthorBookRelationDAO authorBookDAO; 

        public VisitorService()
        {
            visitorDAO = new VisitorDAO();
            purchaseDAO = new PurchaseDAO();
            bookDAO = new BookDAO();
            addressDAO = new AddressDAO();
            wishlistDAO = new WishlistDAO();
            authorBookDAO = new AuthorBookRelationDAO();
        }

        // ================= RELACIJE =================
        private void LoadRelations(Visitor visitor)
        {
            if (visitor == null) return;

            visitor.Address = visitor.AddressId != 0
                ? addressDAO.GetById(visitor.AddressId)
                : null;

            visitor.Purchases = purchaseDAO.GetByVisitor(visitor.Id);
        }

        private void LoadRelations(List<Visitor> visitors)
        {
            foreach (var v in visitors)
                LoadRelations(v);
        }

        // ================= CREATE =================
        public Visitor AddVisitor(Visitor visitor)
        {
            ValidateVisitor(visitor);

            if (visitor.Address != null && visitor.Address.Id == 0)
            {
                var saved = addressDAO.Add(visitor.Address);
                visitor.Address = saved;
                visitor.AddressId = saved.Id;
            }

            return visitorDAO.Add(visitor);
        }

        // ================= UPDATE =================
        public Visitor? UpdateVisitor(Visitor visitor)
        {
            ValidateVisitor(visitor, isUpdate: true);

            if (visitor.Address != null)
            {
                if (visitor.Address.Id == 0)
                {
                    var saved = addressDAO.Add(visitor.Address);
                    visitor.Address = saved;
                }
                else
                {
                    addressDAO.Update(visitor.Address);
                }
                visitor.AddressId = visitor.Address.Id;
            }

            return visitorDAO.Update(visitor);
        }

        // ================= DELETE =================
        public Visitor? RemoveVisitor(int id)
        {
            // kupovine i lista zelja se brisu pre posetioca
            var purchases = purchaseDAO.GetByVisitor(id);
            foreach (var p in purchases)
                purchaseDAO.Remove(p.Id);

            wishlistDAO.RemoveByVisitorId(id);

            return visitorDAO.Remove(id);
        }

        // ================= READ =================
        public Visitor? GetById(int id)
        {
            var visitor = visitorDAO.GetById(id);
            if (visitor != null)
                LoadRelations(visitor); 

            return visitor;
        }

        public List<Visitor> GetAll()
        {
            var visitors = visitorDAO.GetAll();
            LoadRelations(visitors);
            return visitors;
        }
        public Visitor? GetByCardNumber(string cardNumber)
        {
            var visitor = visitorDAO.GetByCardNumber(cardNumber);
            if (visitor != null)
                LoadRelations(visitor);
            return visitor;
        }


        // ================= PRETRAGA 8.19 =================
        // Jedna rec  -> prezime
        // Dve reci   -> prezime, ime
        // Tri reci   -> broj kartice, ime, prezime
        public List<Visitor> Search(string query)
        {
            List<Visitor> results;

            if (string.IsNullOrWhiteSpace(query))
                return visitorDAO.GetAll();

            var parts = query.Split(',', StringSplitOptions.TrimEntries);

            if (parts.Length == 1)
            {
                string lastName = parts[0].ToLower();
                results = visitorDAO.GetAll()
                    .Where(v => v.LastName.ToLower().Contains(lastName))
                    .ToList();
            }
            else if (parts.Length == 2)
            {
                string lastName = parts[0].ToLower();
                string firstName = parts[1].ToLower();
                results = visitorDAO.GetAll()
                    .Where(v => v.LastName.ToLower().Contains(lastName) &&
                                v.FirstName.ToLower().Contains(firstName))
                    .ToList();
            }
            else // tri reci
            {
                string card = parts[0].ToLower();
                string firstName = parts[1].ToLower();
                string lastName = parts[2].ToLower();
                results = visitorDAO.GetAll()
                    .Where(v => v.MembershipCardNumber.ToLower().Contains(card) &&
                                v.FirstName.ToLower().Contains(firstName) &&
                                v.LastName.ToLower().Contains(lastName))
                    .ToList();
            }

            LoadRelations(results);
            return results;
        }



        //validacija!!!!!
        private void ValidateVisitor(Visitor visitor, bool isUpdate = false)
        {
            if (string.IsNullOrWhiteSpace(visitor.FirstName))
                throw new Exception("Ime je obavezno.");

            if (string.IsNullOrWhiteSpace(visitor.LastName))
                throw new Exception("Prezime je obavezno.");

            if (string.IsNullOrWhiteSpace(visitor.MembershipCardNumber))
                throw new Exception("Broj clanske karte je obavezan.");

            var freshDAO = new VisitorDAO();
            var all = freshDAO.GetAll();

            bool cardExists = all.Any(v =>
                v.MembershipCardNumber.Equals(visitor.MembershipCardNumber, StringComparison.OrdinalIgnoreCase)
                && (!isUpdate || v.Id != visitor.Id));

            if (cardExists)
                throw new Exception("Broj clanske karte vec postoji.");

            bool emailExists = all.Any(v =>
                v.Email.Equals(visitor.Email, StringComparison.OrdinalIgnoreCase)
                && (!isUpdate || v.Id != visitor.Id));

            if (emailExists)
                throw new Exception("Email vec postoji.");

            if (visitor.Address == null && addressDAO.GetById(visitor.AddressId) == null)
                throw new Exception($"Adresa sa ID-jem {visitor.AddressId} ne postoji.");
        }



        //funkcionalnost 8.27 #autor_posetioci, prikazivanje posetilaca koji na svojoj listi zelja imaju bar jednu knjigu od tog autora
        public List<Visitor> GetVisitorsWithAuthorOnWishlist(int authorId)
        {
            var bookIds = authorBookDAO.GetAll()
                .Where(ab => ab.AuthorId == authorId)
                .Select(ab => ab.BookId)
                .Distinct()
                .ToList();

            var visitorIds = wishlistDAO.GetAll()
                .Where(vb => bookIds.Contains(vb.BookId))
                .Select(vb => vb.VisitorId)
                .Distinct()
                .ToList();

            var visitors = visitorIds
                .Select(id => visitorDAO.GetById(id))
                .Where(v => v != null)
                .Cast<Visitor>()
                .ToList();

            LoadRelations(visitors);

            return visitors;
        }


        //8.28. #posetilac_autori
        public List<int> GetAuthorIdsOnVisitorWishlist(int visitorId)
        {
            var wishlist = wishlistDAO.GetByVisitorId(visitorId);
            var bookIds = wishlist.Select(vb => vb.BookId).ToList();

            var authorIds = new HashSet<int>();
            foreach (int bookId in bookIds)
            {
                Book? book = bookDAO.GetById(bookId);
                if (book != null)
                {
                    foreach (int authorId in book.AuthorIds)
                        authorIds.Add(authorId);
                }
            }
            return authorIds.ToList();
        }

        // 8.29: poredjenje posetilaca po dve knjige
        public List<Visitor> GetVisitorsWithBothOnWishlist(int bookId1, int bookId2)
        {
            var wishlist = wishlistDAO.GetAll();

            var visitorIds = wishlist
                .Where(vb => vb.BookId == bookId1)
                .Select(vb => vb.VisitorId)
                .Intersect(
                    wishlist
                        .Where(vb => vb.BookId == bookId2)
                        .Select(vb => vb.VisitorId)
                );

            return visitorIds
                .Select(id => visitorDAO.GetById(id))
                .Where(v => v != null)
                .Cast<Visitor>()
                .ToList();
        }

        public List<Visitor> GetVisitorsBoughtFirstNotSecond(int bookId1, int bookId2)
        {
            var allPurchases = purchaseDAO.GetAll();

            var boughtFirst = allPurchases.Where(p => p.BookId == bookId1).Select(p => p.VisitorId).ToHashSet();
            var boughtSecond = allPurchases.Where(p => p.BookId == bookId2).Select(p => p.VisitorId).ToHashSet();

            return boughtFirst
                .Except(boughtSecond)
                .Select(id => visitorDAO.GetById(id))
                .Where(v => v != null)
                .Cast<Visitor>()
                .ToList();
        }

        // ================= PURCHASE LOGIC =================
        public bool AddPurchase(int visitorId, int bookId, int rating, string comment, DateTime purchaseDate)
        {
            if (!visitorDAO.VisitorExists(visitorId))
                return false;

            if (!bookDAO.BookExists(bookId))
                return false;

            var purchase = new Purchase
            {
                VisitorId = visitorId,
                BookId = bookId,
                Rating = rating,
                Comment = comment,
                PurchaseDate = purchaseDate
            };

            purchaseDAO.Add(purchase);
            RecalculateAverageAndStatus(visitorId);

            return true;
        }

        // Ponistavanje kupovine 8.14 - knjiga se prebacuje na listu zelja
        public bool CancelPurchase(int purchaseId, int visitorId)
        {
            Purchase? purchase = purchaseDAO.GetById(purchaseId);
            if (purchase == null) return false;

            int bookId = purchase.BookId; 

            purchaseDAO.Remove(purchaseId);
            RecalculateAverageAndStatus(visitorId);

            // Prebaci na listu zelja
            wishlistDAO.AddBookToWishlist(visitorId, bookId);

            return true;
        }


        private void RecalculateAverageAndStatus(int visitorId)
        {
            var purchases = purchaseDAO.GetByVisitor(visitorId);

            double avg = purchases.Count == 0
                ? 0
                : purchases.Average(p => p.Rating);

            Visitor? visitor = visitorDAO.GetById(visitorId);
            if (visitor == null) return;

            visitor.AverageRating = avg;

            visitor.Status = (purchases.Count >= 3 && avg >= 4.5)
                ? VisitorStatus.VIP
                : VisitorStatus.Regular;

            visitorDAO.Update(visitor);
        }
    }
}
