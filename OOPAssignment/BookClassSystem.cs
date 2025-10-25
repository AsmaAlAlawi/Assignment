using OOPAssig.Moudel;

namespace OOPAssig
{
    internal class BookClassSystem
    {
        static void Main(string[] args)
        {

            Book book1 =new Book("The Great Gatsby", "F. Scott Fitzgerald", 1925, 255922478);
            Book book2 = new Book("The Catcher in the Rye", "J.D. Salinger", 1951, 24858248);
            Book book3 = new Book("On the Origin of Species", "Charles Darwin", 1859, 112588571);

            Console.WriteLine(book1.year);
            Console.WriteLine(book2.Year);
            Console.WriteLine(book3.Year);

        
        }
    }
}
