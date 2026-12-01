namespace HtmlMinifier.Tests
{
    public class FileExtensionTests
    {
        [Fact]
        public void GithubIssue25_ShouldReturnCorrectly()
        {
            Assert.True("test.html".IsHtmlFile());
            Assert.True("codes.js.aspx".IsHtmlFile());
            Assert.True("test.inc".IsHtmlFile());

            Assert.False("codes.aspx.js".IsHtmlFile());
            Assert.False("aspx.codes.js".IsHtmlFile());
        }
    }
}
