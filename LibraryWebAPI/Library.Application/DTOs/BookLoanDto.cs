using Library.Domain.Models;

namespace Library.Application.DTOs
{
    public record BookLoanDto(
        Loan Loan,
        Book Book
    );
}
