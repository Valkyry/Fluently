using Fluently.Framework;

namespace Fluently.Framework.Tests;

public class MaxLengthTests
{
    [Fact]
    public void Constructor_Should_Set_Property_Name_And_Length()
    {
        // Arrange
        var propertyName = "Name";
        var length = 10;

        // Act
        var maxLength = new MaxLength(propertyName, length);

        // Assert
        Assert.Equal(propertyName, maxLength.PropertyName);
        Assert.Equal(length, maxLength.Length);
    }

    [Fact]
    public void Get_Error_Message_When_No_Custom_Message_Should_Return_Default_Message()
    {
        // Arrange
        var propertyName = "Name";
        var length = 10;
        var maxLength = new MaxLength(propertyName, length);

        // Act
        var errorMessage = maxLength.GetErrorMessage();

        // Assert
        Assert.Equal($"{propertyName} exceed {length} characters", errorMessage);
    }

    [Fact]
    public void GetErrorMessage_WhenCustomMessageSet_ShouldReturnCustomMessage()
    {
        // Arrange
        var propertyName = "Name";
        var length = 10;
        var customMessage = "Custom error message";
        var maxLength = new MaxLength(propertyName, length);
        maxLength.SetErrorMessage(customMessage);

        // Act
        var errorMessage = maxLength.GetErrorMessage();

        // Assert
        Assert.Equal(customMessage, errorMessage);
    }

    [Fact]
    public void SetErrorMessage_ShouldUpdateErrorMessage()
    {
        // Arrange
        var propertyName = "Name";
        var length = 10;
        var maxLength = new MaxLength(propertyName, length);
        var firstMessage = "First message";
        var secondMessage = "Second message";

        // Act
        maxLength.SetErrorMessage(firstMessage);
        var firstResult = maxLength.GetErrorMessage();
        maxLength.SetErrorMessage(secondMessage);
        var secondResult = maxLength.GetErrorMessage();

        // Assert
        Assert.Equal(firstMessage, firstResult);
        Assert.Equal(secondMessage, secondResult);
    }

    [Fact]
    public void Accept_ShouldCallVisitOnVisitor()
    {
        // Arrange
        var propertyName = "Name";
        var length = 10;
        var maxLength = new MaxLength(propertyName, length);
        var mockVisitor = new MockValidationVisitor();

        // Act
        maxLength.Accept(mockVisitor);

        // Assert
        Assert.True(mockVisitor.VisitMaxLengthCalled);
        Assert.Same(maxLength, mockVisitor.VisitedMaxLength);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(int.MaxValue)]
    public void Constructor_WithDifferentLengthValues_ShouldSetCorrectly(int length)
    {
        // Arrange
        var propertyName = "TestProperty";

        // Act
        var maxLength = new MaxLength(propertyName, length);

        // Assert
        Assert.Equal(length, maxLength.Length);
    }

    [Theory]
    [InlineData("")]
    [InlineData("PropertyName")]
    [InlineData("VeryLongPropertyNameThatExceedsNormalLength")]
    public void Constructor_WithDifferentPropertyNames_ShouldSetCorrectly(string propertyName)
    {
        // Arrange
        var length = 10;

        // Act
        var maxLength = new MaxLength(propertyName, length);

        // Assert
        Assert.Equal(propertyName, maxLength.PropertyName);
    }

    [Fact]
    public void SetErrorMessage_WithNull_ShouldSetNull()
    {
        // Arrange
        var maxLength = new MaxLength("Name", 10);

        // Act
        maxLength.SetErrorMessage(null!);

        // Assert
        var errorMessage = maxLength.GetErrorMessage();
        Assert.Equal(errorMessage); 
    }

    [Fact]
    public void SetErrorMessage_WithEmptyString_ShouldSetEmptyString()
    {
        // Arrange
        var maxLength = new MaxLength("Name", 10);

        // Act
        maxLength.SetErrorMessage(string.Empty);

        // Assert
        var errorMessage = maxLength.GetErrorMessage();
        Assert.Equal(string.Empty, errorMessage);
    }
}

internal class MockValidationVisitor : IValidationVisitor
{
    public bool VisitMaxLengthCalled { get; private set; }
    public MaxLength? VisitedMaxLength { get; private set; }
    public bool VisitNotNullRuleCalled { get; private set; }
    public NotNullRule? VisitedNotNullRule { get; private set; }

    public void Visit(MaxLength maxLengthRule)
    {
        VisitMaxLengthCalled = true;
        VisitedMaxLength = maxLengthRule;
    }

    public void Visit(NotNullRule notNullRule)
    {
        VisitNotNullRuleCalled = true;
        VisitedNotNullRule = notNullRule;
    }

    public List<string> GetErrors()
    {
        return new List<string>();
    }
}

