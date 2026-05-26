namespace Library.Domain.Models
{
    public record Book(
        string Id,
        string Title,
        string Author,
        string Genre,
        int PublishedYear
    );
}
