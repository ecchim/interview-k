using Library.Domain.Models;
using System.Xml.Linq;

namespace Library.Infrastructure.Parsing
{
    public class LibraryXmlParser
    {
        private const string Unknown = "UNKNOWN";

        public LibraryDataParseResult Parse(string xml)
        {
            List<ParseError> parseErrors = new();

            XDocument? doc;

            try
            {
                doc = XDocument.Parse(xml);
            }
            catch (Exception ex)
            {
                return new LibraryDataParseResult(
                    new LibraryData([], []),
                    new List<ParseError> { new ParseError("XDocument Exception", Unknown, $"Invalid XML format: {ex.Message}") }
                );
            }


            XElement? booksElement = doc.Root?.Element("books");
            XElement? loansElement = doc.Root?.Element("loans");

            if (booksElement is null)
            {
                parseErrors.Add(new ParseError("books", Unknown, "Missing <books> element"));
                return new LibraryDataParseResult(new LibraryData([], []), parseErrors);
            }

            if (loansElement is null)
            {
                parseErrors.Add(new ParseError("loans", Unknown, "Missing <loans> element"));
                return new LibraryDataParseResult(new LibraryData([], []), parseErrors);
            }


            var books = booksElement
                .Elements("book")
                .Select(book => ParseBook(book, parseErrors))
                .OfType<Book>()                         // Bücher mit Fehlern (und damit null), werden nicht zurückgegeben
                .ToList();

            var loans = loansElement
                .Elements("loan")
                .Select(loan => ParseLoan(books, loan, parseErrors))
                .OfType<Loan>()                         // Ausleihen mit Fehlern (und damit null), werden nicht zurückgegeben
                .ToList();

            return new LibraryDataParseResult(new LibraryData(books, loans), parseErrors);
        }

        private Book? ParseBook(XElement e, List<ParseError> errors)
        {
            const string bookType = "book";
            List<ParseError> parseErrors = new();

            var id = e.Attribute("id")?.Value;

            if (string.IsNullOrWhiteSpace(id))
            {
                id = Unknown;
                parseErrors.Add(new ParseError(bookType, Unknown, "Missing required attribute 'id'"));
            }

            var title = e.Element("title")?.Value;
            if (string.IsNullOrWhiteSpace(title))
                parseErrors.Add(new ParseError(bookType, id, $"Missing title"));

            var author = e.Element("author")?.Value;
            if (string.IsNullOrWhiteSpace(author))
                parseErrors.Add(new ParseError(bookType, id, $"Missing author"));

            var genre = e.Element("genre")?.Value;
            if (string.IsNullOrWhiteSpace(genre))
                parseErrors.Add(new ParseError(bookType, id, $"Missing genre"));

            var publishedYearRaw = e.Element("publishedYear")?.Value;

            int publishedYear = 0;
            if (!int.TryParse(publishedYearRaw, out publishedYear))
            {
                parseErrors.Add(new ParseError(bookType, id, $"Invalid publishedYear '{publishedYearRaw}'"));
            }

            if (parseErrors.Any())
            {
                errors.AddRange(parseErrors);
                return null;
            }

            return new Book(
                id,
                title ?? string.Empty,
                author ?? string.Empty,
                genre ?? string.Empty,
                publishedYear
            );
        }


        private Loan? ParseLoan(List<Book> availableBooks, XElement e, List<ParseError> errors)
        {
            const string loanType = "loan";
            List<ParseError> loanErrors = new();

            var id = e.Attribute("id")?.Value;
            if (string.IsNullOrWhiteSpace(id))
            {
                id = Unknown;
                loanErrors.Add(new ParseError(loanType, id, "Missing required attribute 'id'"));
            }

            var bookRef = e.Element("bookRef")?.Value;
            if (string.IsNullOrWhiteSpace(bookRef))
            {
                bookRef = Unknown;
                loanErrors.Add(new ParseError(loanType, id, $"Missing bookRef"));
            }

            if (!availableBooks.Select(book => book.Id).Contains(bookRef) && bookRef != Unknown)
            {
                loanErrors.Add(new ParseError(loanType, id, $"No available book matches with given bookRef: '{bookRef}'"));
            }

            var borrowerElement = e.Element("borrower");
            if (borrowerElement is null)
            {
                loanErrors.Add(new ParseError(loanType, id, $"Missing borrower element"));
            }

            var employeeId = borrowerElement?.Element("employeeId")?.Value;
            var name = borrowerElement?.Element("name")?.Value;

            if (string.IsNullOrWhiteSpace(employeeId))
                loanErrors.Add(new ParseError(loanType, id, $"Missing borrower.employeeId"));

            if (string.IsNullOrWhiteSpace(name))
                loanErrors.Add(new ParseError(loanType, id, $"Missing borrower.name"));

            var loanDate = ParseDate(e.Element("loanDate")?.Value, loanType, id, "loanDate", loanErrors);
            var dueDate = ParseDate(e.Element("dueDate")?.Value, loanType, id, "dueDate", loanErrors);
            var returnDate = ParseNullableDate(e.Element("returnDate")?.Value, loanType, id, "returnDate", loanErrors);

            if (loanErrors.Any())
            {
                errors.AddRange(loanErrors);
                return null;
            }

            return new Loan(
                id,
                bookRef,
                new Borrower(
                    employeeId ?? Unknown,
                    name ?? Unknown
                ),
                loanDate,
                dueDate,
                returnDate
            );
        }

        private DateOnly ParseDate(string? value, string type, string id, string dateNode, List<ParseError> errors)
        {
            if (DateOnly.TryParse(value, out var date))
            { 
                return date;
            }
            else
            {
                errors.Add(new ParseError(type, id, $"Invalid date format for node '{dateNode}': ('{value}')"));
                return default;
            }
        }

        private DateOnly? ParseNullableDate(string? value, string type, string id, string dateNode, List<ParseError> errors)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateOnly.TryParse(value, out var date))
            {
                return date;
            }
            else
            {
                errors.Add(new ParseError(type, id, $"Invalid optional date format for node '{dateNode}': ('{value}')"));
                return null;
            }
        }
    }
}
