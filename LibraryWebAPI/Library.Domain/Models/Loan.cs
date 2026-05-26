namespace Library.Domain.Models
{
    public record Loan(
        string Id,
        string BookRef,
        Borrower Borrower,
        DateOnly LoanDate,
        DateOnly DueDate,
        DateOnly? ReturnDate
    )
    {
        public bool IsReturned => ReturnDate is not null;

        public bool IsOverdue(DateOnly today) => !IsReturned && DueDate < today;

        public int? DurationDays => ReturnDate is null ? null : ReturnDate.Value.DayNumber - LoanDate.DayNumber;
    };

    public record Borrower(
        string EmployeeId,
        string Name
    );
}
