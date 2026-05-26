using Library.Domain.Models;
using Library.Infrastructure.Parsing;

namespace Library.Infrastructure.DataAccess
{
    public class LibraryXmlDataProvider : ILibraryDataProvider
    {
        private readonly string _filePath;

        public LibraryXmlDataProvider(string filePath)
        {
            _filePath = filePath;
        }

        public LibraryDataParseResult Load()
        {
            if (!File.Exists(_filePath))
            {
                return new LibraryDataParseResult(
                    new LibraryData([], []),
                    new List<ParseError>() { new ParseError("File", "Unknown", $"Filepath '{_filePath}' does not exist" ) });
            }

            try
            {
                string xml = File.ReadAllText(_filePath);
                return new LibraryXmlParser().Parse(xml);
            }
            catch (Exception ex) 
            {
                return new LibraryDataParseResult(
                    new LibraryData([], []),
                    new List<ParseError>() { new ParseError("File", "Unknown", $"Could not read from '{_filePath}' Exception: {ex.Message}") });
            }
        }
    }
}
