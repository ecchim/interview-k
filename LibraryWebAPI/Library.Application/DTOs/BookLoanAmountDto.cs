using Library.Domain.Models;

namespace Library.Application.DTOs
{
    public record BookLoanAmountDto(
        Book Book,
        int LoanAmount
    );
}
