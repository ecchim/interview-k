namespace Library.Domain.Models
{
    public record LibraryData(
        IReadOnlyList<Book> Books,
        IReadOnlyList<Loan> Loans
    );
}
