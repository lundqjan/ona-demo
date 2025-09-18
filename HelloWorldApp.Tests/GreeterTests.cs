namespace HelloWorldApp.Tests;

public class GreeterTests
{
    private readonly Greeter _greeter;

    public GreeterTests()
    {
        _greeter = new Greeter();
    }

    [Fact]
    public void GetGreeting_WithValidName_ReturnsPersonalizedGreeting()
    {
        // Arrange
        string name = "Alice";
        string expected = "Hello, Alice!";

        // Act
        string result = _greeter.GetGreeting(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetGreeting_WithNameContainingSpaces_ReturnsPersonalizedGreeting()
    {
        // Arrange
        string name = "John Doe";
        string expected = "Hello, John Doe!";

        // Act
        string result = _greeter.GetGreeting(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetGreeting_WithEmptyString_ReturnsGreetingWithEmptyName()
    {
        // Arrange
        string name = "";
        string expected = "Hello, !";

        // Act
        string result = _greeter.GetGreeting(name);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetDefaultGreeting_ReturnsHelloWorld()
    {
        // Arrange
        string expected = "Hello, World!";

        // Act
        string result = _greeter.GetDefaultGreeting();

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("Bob", "Hello, Bob!")]
    [InlineData("Charlie", "Hello, Charlie!")]
    [InlineData("123", "Hello, 123!")]
    [InlineData("Test User", "Hello, Test User!")]
    public void GetGreeting_WithVariousNames_ReturnsCorrectGreeting(string name, string expected)
    {
        // Act
        string result = _greeter.GetGreeting(name);

        // Assert
        Assert.Equal(expected, result);
    }
}