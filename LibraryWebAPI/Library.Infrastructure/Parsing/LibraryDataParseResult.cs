using Library.Domain.Models;

namespace Library.Infrastructure.Parsing
{
    public record LibraryDataParseResult(
        LibraryData Data,
        IReadOnlyList<ParseError> Errors
    );
}
