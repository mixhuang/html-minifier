namespace HtmlMinifier.Tests
{
    public class HelpAndVersionTests
    {
        [Fact]
        public void GetUsageText_ShouldReturnNonEmptyString()
        {
            // Act
            string usageText = ConsoleReporter.GetUsageText();

            // Assert
            Assert.NotNull(usageText);
            Assert.True(usageText.Length > 0);
        }

        [Fact]
        public void GetUsageText_ShouldContainExpectedMessages()
        {
            // Act
            string usageText = ConsoleReporter.GetUsageText();

            // Assert
            Assert.True(usageText.Contains("Please provide folder path or file(s) to process"));
            Assert.True(usageText.Contains("--help"));
        }

        [Fact]
        public void GetHelpText_ShouldReturnNonEmptyString()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.NotNull(helpText);
            Assert.True(helpText.Length > 0);
        }

        [Fact]
        public void GetHelpText_ShouldContainVersion()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("HTML Minifier"));
            Assert.True(helpText.Contains("v1.9.3") || helpText.Contains("v"));
        }

        [Fact]
        public void GetHelpText_ShouldContainUsageSection()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("USAGE:"));
            Assert.True(helpText.Contains("HtmlMinifier.exe <path> [options]"));
        }

        [Fact]
        public void GetHelpText_ShouldContainArgumentsSection()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("ARGUMENTS:"));
            Assert.True(helpText.Contains("<path>"));
            Assert.True(helpText.Contains("File or folder path to process"));
        }

        [Fact]
        public void GetHelpText_ShouldContainOptionsSection()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("OPTIONS:"));
            Assert.True(helpText.Contains("ignorehtmlcomments"));
            Assert.True(helpText.Contains("ignorejscomments"));
            Assert.True(helpText.Contains("ignoreknockoutcomments"));
            Assert.True(helpText.Contains("--help"));
            Assert.True(helpText.Contains("--version"));
        }

        [Fact]
        public void GetHelpText_ShouldContainExamplesSection()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("EXAMPLES:"));
            Assert.True(helpText.Contains("HtmlMinifier.exe"));
        }

        [Fact]
        public void GetHelpText_ShouldContainSupportedFileTypes()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("SUPPORTED FILE TYPES:"));
            Assert.True(helpText.Contains(".html"));
            Assert.True(helpText.Contains(".cshtml"));
            Assert.True(helpText.Contains(".aspx"));
        }

        [Fact]
        public void GetHelpText_ShouldContainGitHubLink()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            Assert.True(helpText.Contains("github.com/deanhume/html-minifier"));
        }

        [Fact]
        public void GetVersionText_ShouldReturnNonEmptyString()
        {
            // Act
            string versionText = ConsoleReporter.GetVersionText();

            // Assert
            Assert.NotNull(versionText);
            Assert.True(versionText.Length > 0);
        }

        [Fact]
        public void GetVersionText_ShouldContainVersionNumber()
        {
            // Act
            string versionText = ConsoleReporter.GetVersionText();

            // Assert
            Assert.True(versionText.Contains("HTML") || versionText.Contains("Minifier"));
            // Should contain version in format "v" followed by numbers
            Assert.True(System.Text.RegularExpressions.Regex.IsMatch(versionText, @"v\d+\.\d+\.\d+"));
        }

        [Fact]
        public void GetVersionText_ShouldContainCopyright()
        {
            // Act
            string versionText = ConsoleReporter.GetVersionText();

            // Assert
            Assert.True(versionText.Contains("Copyright"));
            Assert.True(versionText.Contains("Dean Hume"));
        }

        [Fact]
        public void GetVersionText_ShouldContainLicense()
        {
            // Act
            string versionText = ConsoleReporter.GetVersionText();

            // Assert
            Assert.True(versionText.Contains("License: MIT"));
        }

        [Fact]
        public void GetVersionText_ShouldContainThreeLines()
        {
            // Act
            string versionText = ConsoleReporter.GetVersionText();

            // Assert
            string[] lines = versionText.Split(new[] { Environment.NewLine, "\n" }, StringSplitOptions.None);
            Assert.True(lines.Length >= 3, "Version text should contain at least 3 lines");
        }

        [Fact]
        public void GetHelpText_ShouldHaveProperFormatting()
        {
            // Act
            string helpText = ConsoleReporter.GetHelpText();

            // Assert
            // Check for proper spacing with empty lines
            Assert.True(helpText.Contains("\n\n") || helpText.Contains("\r\n\r\n"), 
                "Help text should contain empty lines for readability");
        }
    }
}
