namespace Library.Infrastructure.Parsing
{
    public record ParseError(
        string NodeType,
        string Id,
        string Message
    );
}
