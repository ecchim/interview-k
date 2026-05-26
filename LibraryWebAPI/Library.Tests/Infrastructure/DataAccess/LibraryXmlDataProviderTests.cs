using Library.Infrastructure.DataAccess;

namespace Library.Tests.Infrastructure.DataAccess
{
    public class LibraryXmlDataProviderTests
    {
        private readonly string _tempFileDirectory = Path.Combine(Environment.CurrentDirectory, "Temp");

        [Fact]
        public void Load_FileDoesNotExist_ReturnsError()
        {
            var provider = new LibraryXmlDataProvider("non_existing_file.xml");

            var result = provider.Load();


            Assert.Empty(result.Data.Books);
            Assert.Empty(result.Data.Loans);
            Assert.Single(result.Errors);

            var error = result.Errors.First();
            Assert.Equal("File", error.NodeType);
            Assert.Contains("does not exist", error.Message);
        }

        [Fact]
        public void Load_ValidFile_ReturnsParsedData()
        {
            var filePath = Path.GetTempFileName();

            try
            {
                File.WriteAllText(filePath, """
                <library>
                    <books>
                        <book id="B001">
                            <title>Clean Code</title>
                            <author>Robert C. Martin</author>
                            <genre>Fachbuch</genre>
                            <publishedYear>2008</publishedYear>
                        </book>
                    </books>
                    <loans />
                </library>
                """);

                var provider = new LibraryXmlDataProvider(filePath);

                var result = provider.Load();

                Assert.Single(result.Data.Books);
                Assert.Empty(result.Errors);
            }
            finally
            {
                if (File.Exists(filePath))
                    File.Delete(filePath);
            }
        }

        [Fact]
        public void Load_WhenFileReadFails_ReturnsError()
        {
            // Lesefehler durch Angabe eines Verzeichnisses statt Datei erzeugen
            var path = Path.Combine(_tempFileDirectory, Guid.NewGuid().ToString());
            Directory.CreateDirectory(path);

            try
            {
                var provider = new LibraryXmlDataProvider(path);
                var result = provider.Load();

                Assert.Single(result.Errors);

                var error = result.Errors.First();
                Assert.Equal("File", error.NodeType);
                Assert.Equal($"Filepath '{path}' does not exist", error.Message);
            }
            finally
            {
                if (Directory.Exists(path))
                {
                    Directory.Delete(path);
                }
            }
        }
    }
}
