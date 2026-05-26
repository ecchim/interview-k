using Library.Infrastructure.DataAccess;
using Library.Infrastructure.Parsing;

namespace Library.Tests.Infrastructure.Parsing
{
    public class FakeLibraryDataProvider : ILibraryDataProvider
    {
        private readonly LibraryDataParseResult _result;

        public FakeLibraryDataProvider(LibraryDataParseResult result)
        {
            _result = result;
        }

        public LibraryDataParseResult Load() => _result;
    }
}
