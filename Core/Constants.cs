using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{

    public enum SortDirection{Ascending, Descending}

    public static class FileConstants
    {
        public const string AuthorsFile = "authors.txt"; 
        public const string BooksFile = "books.txt";
        public const string WishlistFile = "wishlist.txt";
        public const string PurchasedFile = "purchases.txt";
        public const string AuthorBookRelationFile = "authorbook.txt";
        public const string PublishersFile = "publishers.txt";
        public const string AddressesFile = "addresses.txt";
        public const string VisitorsFile = "visitors.txt";
    }
}
