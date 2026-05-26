export interface OverdueLoansResponse {
    overdueLoans: BookLoanDto[];
    parseErrors: ParseError[];
}

export interface BookLoanDto {
    loan: Loan;
    book: Book;
}

export interface ParseError {
    nodeType: string;
    id: string;
    message: string;
}

interface Loan {
    id: string;
    bookRef: string;
    borrower: Borrower;
    loanDate: string;
    dueDate: string;
    returnDate?: string;
}

interface Borrower {
    employeeId: string;
    name: string;
}

interface Book {
    id: string;
    title: string;
    author: string;
    genre: string;
    publishedYear: number;
}

