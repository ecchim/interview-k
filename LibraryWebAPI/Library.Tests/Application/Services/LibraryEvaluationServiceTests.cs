using Library.Application.Services;
using Library.Domain.Models;
using Library.Infrastructure.Parsing;
using Library.Tests.Infrastructure.Parsing;

namespace Library.Tests.Application.Services
{
    public class LibraryEvaluationServiceTests
    {
        [Fact]
        public void GetOverdueLoans_ReturnsOnlyOverdueLoans()
        {
            var books = new List<Book>
            {
                new("B001", "Clean Code", "Robert C. Martin", "Fachbuch", 2008)
            };

            var loans = new List<Loan>
            {
                // Überfällige Ausleihe
                new(
                    "L001",
                    "B001",
                    new Borrower("E001", "Anna"),
                    DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
                    DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-5)),
                    null
                ),

                // Nicht überfällge Ausleihe
                new(
                    "L002",
                    "B001",
                    new Borrower("E002", "Max"),
                    DateOnly.FromDateTime(DateTime.UtcNow),
                    DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
                    null
                )
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>()
            ));

            var service = new LibraryEvaluationService(provider);

            var result = service.GetOverdueLoans();

            Assert.Single(result.Data);

            var overdue = result.Data.First();
            Assert.Equal("L001", overdue.Loan.Id);
            Assert.Equal("B001", overdue.Book.Id);
            Assert.Equal("Clean Code", overdue.Book.Title);
        }

        [Fact]
        public void GetOverdueLoans_ExcludesNonOverdueLoans()
        {
            var book = new Book(
                "B001",
                "Clean Code",
                "Robert C. Martin",
                "Fachbuch",
                2008
            );

            var books = new List<Book> { book };

            var loans = new List<Loan>
        {
            // Überfällige Ausleihe
            new(
                "L001",
                "B001",
                new Borrower("E001", "Anna"),
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-20)),
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-10)),
                null
            ),

            // Nicht überfällige Ausleihe
            new(
                "L002",
                "B001",
                new Borrower("E002", "Max"),
                DateOnly.FromDateTime(DateTime.UtcNow),
                DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),
                null
            )
        };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetOverdueLoans();

            Assert.Single(result.Data);

            var dto = result.Data.First();
            Assert.Equal("L001", dto.Loan.Id);
            Assert.Equal("B001", dto.Book.Id);
        }

        [Fact]
        public void GetOverdueLoans_WhenNoLoans_ReturnsEmpty()
        {
            var books = new List<Book>
            {
                new("B001", "Clean Code", "Robert C. Martin", "Tech", 2008)
            };

            var loans = new List<Loan>();
            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetOverdueLoans();
            Assert.Empty(result.Data);
            Assert.Empty(result.ParseErrors);
        }


        [Fact]
        public void GetAverageLoanDuration_IgnoresNullReturnDates()
        {
            var books = new List<Book>
            {
                new("B001", "Clean Code", "Robert C. Martin", "Tech", 2008)
            };

            var loans = new List<Loan>
            {
                // Zurückgegeben
                new(
                    "L001",
                    "B001",
                    new Borrower("00E1", "Anna"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-08")
                ),

                // Nicht zurückgegeben
                new(
                    "L002",
                    "B001",
                    new Borrower("E002", "Max"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    null
                )
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetAverageLoanDuration();


            Assert.Equal(7, result.Data);
            Assert.Empty(result.ParseErrors);
        }

        [Fact]
        public void GetAverageLoanDuration_CalculatesCorrectAverage()
        {
            var books = new List<Book>
            {
                new("B001", "Clean Code", "Robert C. Martin", "Tech", 2008)
            };

            var loans = new List<Loan>
            {
                // 2 Tage ausgeliehen
                new(
                    "L001",
                    "B001",
                    new Borrower("E001", "Anna"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-03")
                ),

                // 4 Tage ausgeliehen
                new(
                    "L002",
                    "B001",
                    new Borrower("E002", "Max"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")
                )
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetAverageLoanDuration();

            Assert.Equal(3, result.Data); // (2 + 4) / 2 = 3
            Assert.Empty(result.ParseErrors);
        }

        [Fact]
        public void GetAverageLoanDuration_WhenNoReturnedLoans_ReturnsZero()
        {
            var books = new List<Book>
            {
                new("B1", "Clean Code", "Robert C. Martin", "Tech", 2008)
            };

            var loans = new List<Loan>
            {
                // Wird nicht zurückgegeben
                new(
                    "L001",
                    "B001",
                    new Borrower("E001", "Anna"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    null
                ),

                new(
                    "L002",
                    "B001",
                    new Borrower("E002", "Max"),
                    DateOnly.Parse("2025-02-01"),
                    DateOnly.Parse("2025-02-10"),
                    null
                )
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetAverageLoanDuration();


            Assert.Equal(0, result.Data);
            Assert.Empty(result.ParseErrors);
        }

        [Fact] 
        public void GetTopBooksPerGenre_GroupsByGenre()
        {
            var book1 = new Book("B001", "Clean Code", "Robert C. Martin", "Sachbuch", 2008);
            var book2 = new Book("B002", "Harry Potter", "J.K. Rowling", "Krimi", 2001);

            var books = new List<Book> { book1, book2 };

            var loans = new List<Loan>
            {
                new(
                    "L001",
                    "B001",
                    new Borrower("E001", "Anna"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")
                ),
                new(
                    "L002",
                    "B002",
                    new Borrower("E002", "Max"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")
                )
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetTopBooksPerGenre();
            
            var genres = result.Data.Keys.ToList();


            Assert.Equal(2, genres.Count);
            Assert.Contains("Sachbuch", genres);
            Assert.Contains("Krimi", genres);

            Assert.Single(result.Data["Sachbuch"]);
            Assert.Single(result.Data["Krimi"]);
        }

        [Fact]
        public void GetTopBooksPerGenre_OrdersBooksByLoanCountDescending()
        {
            var book1 = new Book("B001", "Clean Code", "Robert C. Martin", "Sachbuch", 2008);
            var book2 = new Book("B002", "Refactoring", "Martin Fowler", "Sachbuch", 2010);

            var books = new List<Book> { book1, book2 };

            var loans = new List<Loan>
            {
                // 1. Buch => 3 mal ausgeliehen
                new("L001", "B001", new Borrower("E001", "A"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")),

                new("L002", "B001", new Borrower("E002", "B"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")),

                new("L003", "B001", new Borrower("E003", "C"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05")),

                // 2. Buch => 1 mal ausgeliehen
                new("L004", "B002", new Borrower("E004", "D"),
                    DateOnly.Parse("2025-01-01"),
                    DateOnly.Parse("2025-01-10"),
                    DateOnly.Parse("2025-01-05"))
            };

            var data = new LibraryData(books, loans);

            var provider = new FakeLibraryDataProvider(
                new LibraryDataParseResult(data, new List<ParseError>())
            );

            var service = new LibraryEvaluationService(provider);

            var result = service.GetTopBooksPerGenre();

            var sachbuch = result.Data["Sachbuch"];

            Assert.Equal(2, sachbuch.Count);

            Assert.Equal("B001", sachbuch[0].Book.Id);
            Assert.Equal(3, sachbuch[0].LoanAmount);

            Assert.Equal("B002", sachbuch[1].Book.Id);
            Assert.Equal(1, sachbuch[1].LoanAmount);
        }
    }
}
