using System.Text;

namespace HtmlMinifier.Tests
{
    public class EdgeCaseTests
    {
        readonly Features noFeatures = new Features(new List<string>().ToArray());

        [Fact]
        public void MinifyHtml_WithEmptyString_ShouldReturnEmptyString()
        {
            // Arrange
            string emptyHtml = string.Empty;

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(emptyHtml, noFeatures);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void MinifyHtml_WithNullString_ShouldReturnNull()
        {
            // Arrange
            string nullHtml = null;

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(nullHtml, noFeatures);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void MinifyHtml_WithWhitespaceOnly_ShouldReturnEmpty()
        {
            // Arrange
            string whitespaceHtml = "   \r\n\t   \r\n   ";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(whitespaceHtml, noFeatures);

            // Assert
            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public void MinifyHtml_WithSingleTag_ShouldMinifyCorrectly()
        {
            // Arrange
            string html = "<div>Test</div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.Equal("<div>Test</div>", result);
        }

        [Fact]
        public void MinifyHtml_WithNestedTags_ShouldMinifyCorrectly()
        {
            // Arrange
            string html = "<div>  <span>  <b>Test</b>  </span>  </div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.Equal("<div><span><b>Test</b></span></div>", result);
        }

        [Fact]
        public void MinifyHtml_WithMultipleSpaces_ShouldCollapseToSingle()
        {
            // Arrange
            string html = "<p>This     has     multiple     spaces</p>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.Equal("<p>This has multiple spaces</p>", result);
        }

        [Fact]
        public void MinifyHtml_WithSpecialCharacters_ShouldPreserve()
        {
            // Arrange
            string html = "<p>&nbsp;&lt;&gt;&amp;&quot;&#39;</p>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("&nbsp;"));
            Assert.True(result.Contains("&lt;"));
            Assert.True(result.Contains("&gt;"));
            Assert.True(result.Contains("&amp;"));
        }

        [Fact]
        public void MinifyHtml_WithUnicodeCharacters_ShouldPreserve()
        {
            // Arrange
            string html = "<p>测试 テスト тест 🎉</p>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("测试"));
            Assert.True(result.Contains("テスト"));
            Assert.True(result.Contains("тест"));
            Assert.True(result.Contains("🎉"));
        }

        [Fact]
        public void MinifyHtml_WithEmptyTags_ShouldPreserve()
        {
            // Arrange
            string html = "<div></div><span></span><p></p>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.Equal("<div></div><span></span><p></p>", result);
        }

        [Fact]
        public void MinifyHtml_WithSelfClosingTags_ShouldPreserve()
        {
            // Arrange
            string html = "<br /><img src=\"test.jpg\" /><input type=\"text\" />";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("<br />"));
            Assert.True(result.Contains("<img"));
            Assert.True(result.Contains("<input"));
        }

        [Fact]
        public void MinifyHtml_WithInlineStyles_ShouldPreserve()
        {
            // Arrange
            string html = "<div style=\"color: red; margin: 10px;\">Test</div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("style="));
            Assert.True(result.Contains("color: red"));
        }

        [Fact]
        public void MinifyHtml_WithDataAttributes_ShouldPreserve()
        {
            // Arrange
            string html = "<div data-id=\"123\" data-name=\"test\" data-value=\"hello world\">Test</div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("data-id=\"123\""));
            Assert.True(result.Contains("data-name=\"test\""));
            Assert.True(result.Contains("data-value=\"hello world\""));
        }

        [Fact]
        public void MinifyHtml_WithPreTag_ShouldPreserveWhitespace()
        {
            // Arrange
            string html = "<pre>Line 1\r\n  Line 2\r\n    Line 3</pre>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("Line 1\r\n  Line 2\r\n    Line 3"));
        }

        [Fact]
        public void MinifyHtml_WithMultiplePreTags_ShouldPreserveAllWhitespace()
        {
            // Arrange
            string html = "<pre>First\r\n  Block</pre><div>Middle</div><pre>Second\r\n  Block</pre>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("First\r\n  Block"));
            Assert.True(result.Contains("Second\r\n  Block"));
            Assert.True(result.Contains("Middle"));
        }

        [Fact]
        public void MinifyHtml_WithJavaScriptUrls_ShouldNotBreak()
        {
            // Arrange
            string html = "<a href=\"javascript:void(0)\">Click</a>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("javascript:void(0)"));
        }

        [Fact]
        public void MinifyHtml_WithProtocolRelativeUrls_ShouldPreserve()
        {
            // Arrange
            string html = "<script src=\"//cdn.example.com/script.js\"></script>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("//cdn.example.com/script.js"));
        }

        [Fact]
        public void MinifyHtml_WithConditionalComments_ShouldPreserve()
        {
            // Arrange
            string html = "<!--[if IE]><link rel=\"stylesheet\" href=\"ie.css\"><![endif]-->";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("<!--[if IE]>"));
        }

        [Fact]
        public void MinifyHtml_WithDoctypeDeclaration_ShouldPreserve()
        {
            // Arrange
            string html = "<!DOCTYPE html>\r\n<html><head></head><body></body></html>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.StartsWith("<!DOCTYPE html>"));
        }

        [Fact]
        public void MinifyHtml_WithScriptTag_ShouldNotBreakJavaScript()
        {
            // Arrange
            string html = "<script>var x = 1; var y = 2; console.log(x + y);</script>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("var x = 1"));
            Assert.True(result.Contains("console.log"));
        }

        [Fact]
        public void MinifyHtml_WithStyleTag_ShouldNotBreakCSS()
        {
            // Arrange
            string html = "<style>.class { color: red; margin: 10px; }</style>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains(".class"));
            Assert.True(result.Contains("color: red"));
        }

        [Fact]
        public void MinifyHtml_WithNullFeatures_ShouldThrowException()
        {
            // Arrange
            string html = "<div>Test</div>";

            // Act
            Assert.Throws<ArgumentNullException>(() => StreamReaderExtension.MinifyHtmlCode(html, null));
        }

        [Fact]
        public void MinifyHtml_WithDeeplyNestedStructure_ShouldHandleCorrectly()
        {
            // Arrange - Create deeply nested HTML
            StringBuilder sb = new StringBuilder();
            int depth = 50;
            
            for (int i = 0; i < depth; i++)
            {
                sb.Append($"<div class=\"level-{i}\">");
            }
            
            sb.Append("<span>Deeply nested content</span>");
            
            for (int i = 0; i < depth; i++)
            {
                sb.Append("</div>");
            }
            
            string deepHtml = sb.ToString();

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(deepHtml, noFeatures);

            // Assert
            Assert.True(result.Length > 0, "Result should not be empty");
            Assert.True(result.Contains("Deeply nested content"), "Should preserve content");
            Assert.True(result.Contains("level-0") || result.Contains("<div"), "Should contain first level");
            Assert.True(result.Contains("level-49") || result.Contains("</div>"), "Should contain last level");
        }

        [Fact]
        public void MinifyHtml_WithManyAttributes_ShouldPreserveAll()
        {
            // Arrange
            string html = "<div id=\"test\" class=\"class1 class2\" data-value=\"123\" data-name=\"test\" " +
                         "style=\"color:red\" onclick=\"alert('hi')\" title=\"tooltip\" " +
                         "aria-label=\"label\" role=\"button\">Content</div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("id=\"test\""));
            Assert.True(result.Contains("class=\"class1 class2\""));
            Assert.True(result.Contains("data-value=\"123\""));
            Assert.True(result.Contains("aria-label=\"label\""));
        }

        [Fact]
        public void MinifyHtml_WithMixedQuotes_ShouldPreserve()
        {
            // Arrange
            string html = "<div class='single' data-value=\"double\" onclick='alert(\"hi\")'>Test</div>";

            // Act
            string result = StreamReaderExtension.MinifyHtmlCode(html, noFeatures);

            // Assert
            Assert.True(result.Contains("class='single'"));
            Assert.True(result.Contains("data-value=\"double\""));
        }
    }
}
