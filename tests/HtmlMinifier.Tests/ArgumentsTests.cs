namespace HtmlMinifier.Tests;

public class ArgumentsTests
{
    [Fact]
    public void FindValuesInArgs_WithIgnores_ShouldReturnCorrectly()
    {
        // Arrange
        List<string> argsList = ["ignorehtmlcomments", "ignorejscomments", "ignoreknockoutcomments"];

        // Act
        Features disabledFeatures = new([.. argsList]);

        // Assert
        Assert.True(disabledFeatures.IgnoreHtmlComments);
        Assert.True(disabledFeatures.IgnoreJsComments);
        Assert.True(disabledFeatures.IgnoreKnockoutComments);
    }

    [Fact]
    public void FindValuesInArgs_WithOneIgnore_ShouldReturnCorrectly()
    {
        // Arrange
        List<string> argsList = ["ignorehtmlcomments"];

        // Act
        Features disabledFeatures = new([.. argsList]);

        // Assert
        Assert.True(disabledFeatures.IgnoreHtmlComments);
        Assert.False(disabledFeatures.IgnoreJsComments);
        Assert.False(disabledFeatures.IgnoreKnockoutComments);
    }
}
