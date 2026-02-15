namespace EkolCase.Test;

public class ReplaceRepeatStarTests
{
    private const string TestString = "aabbbistanbulaaassskkkk b bbbbbcacaankara";

    [Fact]
    public void ReplaceRepeatStar_WhenN9_NoReplacementNeeded()
    {
        // Arrange
        int n = 9;
        string expected = "aabbbistanbulaaassskkkk b bbbbbcacaankara";

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenN5_ReplacesOnlyBFiveInARow()
    {
        // Arrange
        int n = 5;
        string expected = "aabbbistanbulaaassskkkk b *****cacaankara";

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenN4_ReplacesFourOrMoreInARow()
    {
        // Arrange
        int n = 4;
        string expected = "aabbbistanbulaaasss**** b *****cacaankara";

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenN3_ReplacesThreeOrMoreInARow()
    {
        // Arrange
        int n = 3;
        string expected = "aa***istanbul********** b *****cacaankara";

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenN2_ReplacesTwoOrMoreInARow()
    {
        // Arrange
        int n = 2;
        string expected = "*****istanbul********** b *****cac**nkara";

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenEmptyString_ReturnsEmptyString()
    {
        // Arrange
        string input = "";
        int n = 3;

        // Act
        string result = ReplaceRepeatStar.Replace(input, n);

        // Assert
        Assert.Equal("", result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenNullString_ReturnsNull()
    {
        // Arrange
        string? input = null;
        int n = 3;

        // Act
        string? result = ReplaceRepeatStar.Replace(input, n);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenNIsZero_ReturnsOriginalString()
    {
        // Arrange
        int n = 0;

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(TestString, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenNIsNegative_ReturnsOriginalString()
    {
        // Arrange
        int n = -1;

        // Act
        string result = ReplaceRepeatStar.Replace(TestString, n);

        // Assert
        Assert.Equal(TestString, result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenNoRepeatingCharacters_ReturnsOriginalString()
    {
        // Arrange
        string input = "abcdefg";
        int n = 2;

        // Act
        string result = ReplaceRepeatStar.Replace(input, n);

        // Assert
        Assert.Equal("abcdefg", result);
    }

    [Fact]
    public void ReplaceRepeatStar_WhenSingleCharacter_ReturnsOriginalString()
    {
        // Arrange
        string input = "a";
        int n = 2;

        // Act
        string result = ReplaceRepeatStar.Replace(input, n);

        // Assert
        Assert.Equal("a", result);
    }
}