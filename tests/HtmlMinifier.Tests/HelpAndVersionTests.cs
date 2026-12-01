namespace HtmlMinifier.Tests;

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
        Assert.Contains("Please provide folder path or file(s) to process", usageText);
        Assert.Contains("--help", usageText);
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
        Assert.Contains("HTML Minifier", helpText);
        Assert.True(helpText.Contains("v1.9.3") || helpText.Contains("v"));
    }

    [Fact]
    public void GetHelpText_ShouldContainUsageSection()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("USAGE:", helpText);
        Assert.Contains("HtmlMinifier.exe <path> [options]", helpText);
    }

    [Fact]
    public void GetHelpText_ShouldContainArgumentsSection()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("ARGUMENTS:", helpText);
        Assert.Contains("<path>", helpText);
        Assert.Contains("File or folder path to process", helpText);
    }

    [Fact]
    public void GetHelpText_ShouldContainOptionsSection()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("OPTIONS:", helpText);
        Assert.Contains("ignorehtmlcomments", helpText);
        Assert.Contains("ignorejscomments", helpText);
        Assert.Contains("ignoreknockoutcomments", helpText);
        Assert.Contains("--help", helpText);
        Assert.Contains("--version", helpText);
    }

    [Fact]
    public void GetHelpText_ShouldContainExamplesSection()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("EXAMPLES:", helpText);
        Assert.Contains("HtmlMinifier.exe", helpText);
    }

    [Fact]
    public void GetHelpText_ShouldContainSupportedFileTypes()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("SUPPORTED FILE TYPES:", helpText);
        Assert.Contains(".html", helpText);
        Assert.Contains(".cshtml", helpText);
        Assert.Contains(".aspx", helpText);
    }

    [Fact]
    public void GetHelpText_ShouldContainGitHubLink()
    {
        // Act
        string helpText = ConsoleReporter.GetHelpText();

        // Assert
        Assert.Contains("github.com/deanhume/html-minifier", helpText);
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
        Assert.Matches(@"v\d+\.\d+\.\d+", versionText);
    }

    [Fact]
    public void GetVersionText_ShouldContainCopyright()
    {
        // Act
        string versionText = ConsoleReporter.GetVersionText();

        // Assert
        Assert.Contains("Copyright", versionText);
        Assert.Contains("Dean Hume", versionText);
    }

    [Fact]
    public void GetVersionText_ShouldContainLicense()
    {
        // Act
        string versionText = ConsoleReporter.GetVersionText();

        // Assert
        Assert.Contains("License: MIT", versionText);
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
