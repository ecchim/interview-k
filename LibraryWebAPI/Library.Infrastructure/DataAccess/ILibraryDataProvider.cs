using Library.Infrastructure.Parsing;

namespace Library.Infrastructure.DataAccess
{
    // Interface, weil DataProvider (bzw. Repositories) durchaus auf Basis
    // neuer Anforderungen wechseln bzw. erweitert werden können.
    // z.B. aktuell nur XML, irgendwann JSON und dann noch irgendeine SQL-Datenbank
    public interface ILibraryDataProvider
    {
        LibraryDataParseResult Load();
    }
}
