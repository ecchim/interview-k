using Library.Infrastructure.Parsing;

namespace Library.Tests.Infrastructure.Parsing
{
    public class LibraryXmlParserTests
    {
        private readonly string _xmlFilepathCorrectData = Path.Combine(Environment.CurrentDirectory, "Data/library.xml");

        [Fact]
        public void Parse_ValidXml_ReturnsBooksAndLoansWithoutErrors()
        {
            var xml = File.ReadAllText(_xmlFilepathCorrectData);
            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);


            Assert.Empty(result.Errors);

            var book = result.Data.Books.First();
            Assert.Equal("B001", book.Id);
            Assert.Equal("Clean Code", book.Title);
            Assert.Equal("Robert C. Martin", book.Author);
            Assert.Equal("Fachbuch", book.Genre);
            Assert.Equal(2008, book.PublishedYear);


            var loan = result.Data.Loans.First();
            Assert.Equal("L001", loan.Id);
            Assert.Equal("B001", loan.BookRef);
            Assert.Equal("E001", loan.Borrower.EmployeeId);
            Assert.Equal("Anna Schmidt", loan.Borrower.Name);

            Assert.Equal(new DateOnly(2025, 9, 10), loan.LoanDate);
            Assert.Equal(new DateOnly(2025, 10, 10), loan.DueDate);
            Assert.Equal(new DateOnly(2025, 10, 8), loan.ReturnDate);
        }

        [Fact]
        public void Parse_InvalidXml_ReturnsXDocumentError()
        {
            var invalidXml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <!-- Closing Tags ausgelassen -->
                """;

            var parser = new LibraryXmlParser();


            var result = parser.Parse(invalidXml);

            Assert.Empty(result.Data.Books);
            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("XDocument Exception", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.StartsWith("Invalid XML format", error.Message);
        }

        [Fact]
        public void Parse_MissingRoot_ReturnsXDocumentError()
        {
            var xml = """
                <!-- Root Element fehlt komplett -->
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("XDocument Exception", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.StartsWith("Invalid XML format", error.Message);
        }

        [Fact]
        public void Parse_MissingBooksElement_ReturnsError()
        {
            var xml = """
                <library>
                  <loans>
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("books", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.Equal("Missing <books> element", error.Message);
        }

        [Fact]
        public void Parse_MissingLoansElement_ReturnsError()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loans", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.Equal("Missing <loans> element", error.Message);
        }

        [Fact]
        public void Parse_BookMissingTitle_IsExcludedAndErrorAdded()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("B001", error.Id);
            Assert.Equal("Missing title", error.Message);
        }

        [Fact]
        public void Parse_BookMissingAuthor_IsExcludedAndErrorAdded()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("B001", error.Id);
            Assert.Equal("Missing author", error.Message);
        }

        [Fact]
        public void Parse_BookMissingGenre_IsExcludedAndErrorAdded()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("B001", error.Id);
            Assert.Equal("Missing genre", error.Message);
        }

        [Fact]
        public void Parse_BookMissingId_IsExcludedAndErrorAdded()
        {
            var xml = """
                <library>
                  <books>
                    <book>
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.Equal("Missing required attribute 'id'", error.Message);
        }

        [Fact]
        public void Parse_BookInvalidPublishedYear_IsExcludedAndErrorAdded()
        {
            string invalidYear = "2008x";

            var xml = $"""
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>{invalidYear}</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Books);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("B001", error.Id);
            Assert.Equal($"Invalid publishedYear '{invalidYear}'", error.Message);
        }

        [Fact]
        public void Parse_OneInvalidBook_OneValidBook_ReturnsOnlyValidBook()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>

                    <book id="B002">
                      <title>Clean Architecture</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2017</publishedYear>
                    </book>
                  </books>

                  <loans>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Single(result.Data.Books);

            var book = result.Data.Books.First();
            Assert.Equal("B002", book.Id);
            Assert.Equal("Clean Architecture", book.Title);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("book", error.NodeType);
            Assert.Equal("B001", error.Id);
            Assert.Equal("Missing title", error.Message);
        }

        [Fact]
        public void Parse_LoanMissingBorrower_IsExcludedAndErrorAdded()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Loans);
            Assert.NotEmpty(result.Errors);
            Assert.True(result.Errors.Count == 3);

            var borrowerError = result.Errors[0];
            Assert.Equal("loan", borrowerError.NodeType);
            Assert.Equal("L001", borrowerError.Id);
            Assert.Equal("Missing borrower element", borrowerError.Message);

            var borrowerEmployeeIdError = result.Errors[1];
            Assert.Equal("loan", borrowerEmployeeIdError.NodeType);
            Assert.Equal("L001", borrowerEmployeeIdError.Id);
            Assert.Equal("Missing borrower.employeeId", borrowerEmployeeIdError.Message);

            var borrowerNameError = result.Errors[2];
            Assert.Equal("loan", borrowerNameError.NodeType);
            Assert.Equal("L001", borrowerNameError.Id);
            Assert.Equal("Missing borrower.name", borrowerNameError.Message);
        }

        [Fact]
        public void Parse_LoanUnknownBookRef_IsExcludedAndAddsError()
        {
            string bookRef = "B100";

            var xml = $"""
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <loan id="L001">
                      <bookRef>{bookRef}</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("L001", error.Id);
            Assert.Equal($"No available book matches with given bookRef: '{bookRef}'", error.Message);
        }

        [Fact]
        public void Parse_LoanMissingBookRef_AddsError()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <loan id="L001">
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);


            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("L001", error.Id);
            Assert.Equal("Missing bookRef", error.Message);
        }

        [Fact]
        public void Parse_LoanMissingId_AddsError()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <loan>
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("UNKNOWN", error.Id);
            Assert.Equal("Missing required attribute 'id'", error.Message);
        }

        [Fact]
        public void Parse_LoanInvalidLoanDate_AddsError()
        {
            string invalidDate = "2028-150-20";
            var xml = $"""
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>{invalidDate}</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("L001", error.Id);
            Assert.Contains("loanDate", error.Message);
            Assert.Contains("Invalid date format", error.Message);
        }

        [Fact]
        public void Parse_LoanInvalidDueDate_AddsError()
        {
            string invalidDate = "2028-150-20";

            var xml = $"""
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <!-- Invalid loan: bad dueDate -->
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>{invalidDate}</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);


            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("L001", error.Id);
            Assert.Contains("dueDate", error.Message);
            Assert.Contains("Invalid date format", error.Message);
        }

        [Fact]
        public void Parse_LoanInvalidReturnDate_AddsError()
        {
            string invalidDate = "2028-150-20";

            var xml = $"""
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <!-- Invalid loan: bad returnDate -->
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                      <returnDate>{invalidDate}</returnDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("loan", error.NodeType);
            Assert.Equal("L001", error.Id);
            Assert.Contains("returnDate", error.Message);
            Assert.Contains("Invalid optional date format", error.Message);
        }

        [Fact]
        public void Parse_OneInvalidLoan_OneValidLoan_ReturnsOnlyValidLoan()
        {
            var xml = """
                <library>
                  <books>
                    <book id="B001">
                      <title>Clean Code</title>
                      <author>Robert C. Martin</author>
                      <genre>Fachbuch</genre>
                      <publishedYear>2008</publishedYear>
                    </book>
                  </books>

                  <loans>
                    <!-- Borrower fehlt hier -->
                    <loan id="L001">
                      <bookRef>B001</bookRef>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>

                    <!-- Hier passt alles -->
                    <loan id="L002">
                      <bookRef>B001</bookRef>
                      <borrower>
                        <employeeId>E001</employeeId>
                        <name>Anna Schmidt</name>
                      </borrower>
                      <loanDate>2025-09-10</loanDate>
                      <dueDate>2025-10-10</dueDate>
                    </loan>
                  </loans>
                </library>
                """;

            var parser = new LibraryXmlParser();

            var result = parser.Parse(xml);

            Assert.Single(result.Data.Loans);

            var loan = result.Data.Loans.First();
            Assert.Equal("L002", loan.Id);
            Assert.True(result.Errors.Count() == 3);

            var borrowerError = result.Errors[0];
            Assert.Equal("loan", borrowerError.NodeType);
            Assert.Equal("L001", borrowerError.Id);
            Assert.Equal("Missing borrower element", borrowerError.Message);

            var borrowerEmployeeIdError = result.Errors[1];
            Assert.Equal("loan", borrowerEmployeeIdError.NodeType);
            Assert.Equal("L001", borrowerEmployeeIdError.Id);
            Assert.Equal("Missing borrower.employeeId", borrowerEmployeeIdError.Message);

            var borrowerNameError = result.Errors[2];
            Assert.Equal("loan", borrowerNameError.NodeType);
            Assert.Equal("L001", borrowerNameError.Id);
            Assert.Equal("Missing borrower.name", borrowerNameError.Message);
        }
    }
}
