using Library.Application.DTOs;
using Library.Application.Results;
using Library.Domain.Models;
using Library.Infrastructure.DataAccess;
using Library.Infrastructure.Parsing;

namespace Library.Application.Services
{
    public class LibraryEvaluationService
    {
        private const int _amountOfTopBooks = 3;

        private readonly ILibraryDataProvider _dataProvider;

        public LibraryEvaluationService(ILibraryDataProvider dataProvider)
        {
            _dataProvider = dataProvider;
        }

        public LibraryEvaluationResult<IReadOnlyCollection<BookLoanDto>> GetOverdueLoans()
        {
            LibraryDataParseResult result = _dataProvider.Load();

            Dictionary<string, Book> booksById = result.Data.Books.ToDictionary(b => b.Id);

            List<BookLoanDto> overdueItems = result.Data.Loans
                .Where(loan => loan.IsOverdue(DateOnly.FromDateTime(DateTime.UtcNow)))
                .Select(loan => new BookLoanDto(
                    loan, 
                    booksById[loan.BookRef]
                ))
                .ToList();

            return new(overdueItems, result.Errors);
        }

        public LibraryEvaluationResult<IReadOnlyDictionary<string, List<BookLoanAmountDto>>> GetTopBooksPerGenre()
        {
            LibraryDataParseResult result = _dataProvider.Load();
            LibraryData data = result.Data;

            Dictionary<string, List<BookLoanDto>> bookLoansByGenre = GetBookLoansByGenre(result);
            Dictionary<string, List<BookLoanAmountDto>> bookLoansByGenreOrdered = GetBooksOrderedByLoanAmount(bookLoansByGenre);
            Dictionary<string, List<BookLoanAmountDto>> topBookLoansByGenreOrdered = GetTopBooksPerGenre(bookLoansByGenreOrdered, _amountOfTopBooks);

            return new(topBookLoansByGenreOrdered, result.Errors);
        }

        public LibraryEvaluationResult<double> GetAverageLoanDuration()
        {
            var result = _dataProvider.Load();

            var loansWithReturnDates = result.Data.Loans
                .Where(loan => loan.ReturnDate is not null)
                .ToList();

            double averageLoanDurationDays = 0.0;

            if (loansWithReturnDates.Any())
            {
                averageLoanDurationDays = loansWithReturnDates
                    .Average(loan => loan.DurationDays ?? 0);
            }

            return new(averageLoanDurationDays, result.Errors);
        }



        private Dictionary<string, List<BookLoanDto>> GetBookLoansByGenre(LibraryDataParseResult result)
        {
            Dictionary<string, Book> booksById = result.Data.Books.ToDictionary(b => b.Id);

            Dictionary<string, List<BookLoanDto>> bookLoansByGenre = result.Data.Loans
                .Select(loan => new BookLoanDto(
                    loan,
                    booksById[loan.BookRef]
                ))
                .GroupBy(bookLoan => bookLoan.Book.Genre)
                .ToDictionary(
                    grp => grp.Key,
                    grp => grp.ToList());
            return bookLoansByGenre;
        }

        private Dictionary<string, List<BookLoanAmountDto>> GetBooksOrderedByLoanAmount(Dictionary<string, List<BookLoanDto>> bookLoansByGenre)
        {
            Dictionary<string, List<BookLoanAmountDto>> bookLoansByGenreOrdered = new();

            foreach (var genreAndBookLoans in bookLoansByGenre)
            {
                string genre = genreAndBookLoans.Key;
                List<BookLoanDto> bookLoans = genreAndBookLoans.Value;

                var booksOrdered = bookLoans.GroupBy(bookLoan => bookLoan.Book)
                    .OrderByDescending(b => b.Count())
                    .Select(b => new BookLoanAmountDto(b.Key, b.Count()))
                    .ToList();

                bookLoansByGenreOrdered.Add(genreAndBookLoans.Key, booksOrdered);
            }

            return bookLoansByGenreOrdered;
        }

        private Dictionary<string, List<BookLoanAmountDto>> GetTopBooksPerGenre(Dictionary<string, List<BookLoanAmountDto>> bookLoansByGenre, int amount)
        {
            // Pauschale Rückgabe der obersten sortierten Einträge in der Liste.
            // D.h. wenn z.B. auf Platz 3 der meisten Ausleihen mehrere Bücher dieselbe
            // Anzahl an Ausleihen haben, wird einfach das oberste genommen.
            return bookLoansByGenre.ToDictionary(
                genre => genre.Key,
                genre => genre.Value
                    .Take(amount)
                    .ToList()
            );
        }
    }
}
