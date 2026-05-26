using Library.Infrastructure.Parsing;

namespace Library.Application.Results
{
    public record LibraryEvaluationResult<T>(
        T Data,
        IReadOnlyCollection<ParseError> ParseErrors
    );
}
