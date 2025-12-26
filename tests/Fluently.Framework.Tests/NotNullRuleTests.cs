using Fluently.Framework;

namespace Fluently.Framework.Tests;

public class NotNullRuleTests
{
    [Fact]
    public void Constructor_ShouldSetPropertyName()
    {
        // Arrange
        var propertyName = "Name";

        // Act
        var notNullRule = new NotNullRule(propertyName);

        // Assert
        Assert.Equal(propertyName, notNullRule.PropertyName);
    }

    [Fact]
    public void GetErrorMessage_WhenNoCustomMessage_ShouldReturnDefaultMessage()
    {
        // Arrange
        var propertyName = "Name";
        var notNullRule = new NotNullRule(propertyName);

        // Act
        var errorMessage = notNullRule.GetErrorMessage();

        // Assert
        Assert.Equal($"{propertyName} is Null", errorMessage);
    }

    [Fact]
    public void GetErrorMessage_WhenCustomMessageSet_ShouldReturnCustomMessage()
    {
        // Arrange
        var propertyName = "Name";
        var customMessage = "Custom error message";
        var notNullRule = new NotNullRule(propertyName);
        notNullRule.SetErrorMessage(customMessage);

        // Act
        var errorMessage = notNullRule.GetErrorMessage();

        // Assert
        Assert.Equal(customMessage, errorMessage);
    }

    [Fact]
    public void SetErrorMessage_ShouldUpdateErrorMessage()
    {
        // Arrange
        var propertyName = "Name";
        var notNullRule = new NotNullRule(propertyName);
        var firstMessage = "First message";
        var secondMessage = "Second message";

        // Act
        notNullRule.SetErrorMessage(firstMessage);
        var firstResult = notNullRule.GetErrorMessage();
        notNullRule.SetErrorMessage(secondMessage);
        var secondResult = notNullRule.GetErrorMessage();

        // Assert
        Assert.Equal(firstMessage, firstResult);
        Assert.Equal(secondMessage, secondResult);
    }

    [Fact]
    public void Accept_ShouldCallVisitOnVisitor()
    {
        // Arrange
        var propertyName = "Name";
        var notNullRule = new NotNullRule(propertyName);
        var mockVisitor = new MockValidationVisitor();

        // Act
        notNullRule.Accept(mockVisitor);

        // Assert
        Assert.True(mockVisitor.VisitNotNullRuleCalled);
        Assert.Same(notNullRule, mockVisitor.VisitedNotNullRule);
    }

    [Theory]
    [InlineData("")]
    [InlineData("PropertyName")]
    [InlineData("VeryLongPropertyNameThatExceedsNormalLength")]
    public void Constructor_WithDifferentPropertyNames_ShouldSetCorrectly(string propertyName)
    {
        // Act
        var notNullRule = new NotNullRule(propertyName);

        // Assert
        Assert.Equal(propertyName, notNullRule.PropertyName);
    }

    [Fact]
    public void SetErrorMessage_WithNull_ShouldSetNull()
    {
        // Arrange
        var notNullRule = new NotNullRule("Name");

        // Act
        notNullRule.SetErrorMessage(null!);

        // Assert
        var errorMessage = notNullRule.GetErrorMessage();
        Assert.Equal("Name is Null", errorMessage); 
    }

    [Fact]
    public void SetErrorMessage_WithEmptyString_ShouldSetEmptyString()
    {
        // Arrange
        var notNullRule = new NotNullRule("Name");

        // Act
        notNullRule.SetErrorMessage(string.Empty);

        // Assert
        var errorMessage = notNullRule.GetErrorMessage();
        Assert.Equal(string.Empty, errorMessage);
    }

    [Fact]
    public void GetErrorMessage_AfterSettingAndClearing_ShouldReturnDefault()
    {
        // Arrange
        var notNullRule = new NotNullRule("Name");
        notNullRule.SetErrorMessage("Custom message");

        // Act
        notNullRule.SetErrorMessage(null!);
        var errorMessage = notNullRule.GetErrorMessage();

        // Assert
        Assert.Equal("Name is Null", errorMessage);
    }
}

