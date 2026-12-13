
using HolaMundoDocker;

namespace HolaMundoDocker.Tests;

public class GreetingServiceTests
{
    [Fact]
    public void GetGreeting_ShouldReturnHelloWorld()
    {
        // Arrange

        // Act
        var result = GreetingService.GetGreeting();

        // Assert
        Assert.Equal("¡Hola, mundo!", result);
    }
}
