using FluentAssertions;

namespace AdventuresInAlgorithmsTests;

public class LinkedListTests
{
    [Fact]
    public void PushShouldAddEachItemToTheList()
    {
        // Arrange
        var list = AdventuresInAlgorithms.LinkedList<int>.Empty;
        
        // Act
        list = list.Push(10).Push(20).Push(30).Push(40).Push(50);
        
        // Assert
        list.ToString().Should().Be("50 40 30 20 10");
    }
}
