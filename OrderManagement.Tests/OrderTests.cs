using FluentAssertions;
using OrderManagement.Domain.Entities;
using Xunit;

namespace OrderManagement.Tests;

public class OrderTests
{
    [Fact]
    public void AddItem_Should_Update_TotalAmount()
    {
        // Arrange
        var order = new Order(1); // CustomerId 1
        
        // Act
        order.AddItem("Burger", 2, 10.0m);
        order.AddItem("Soda", 1, 5.0m);

        // Assert
        order.TotalAmount.Should().Be(25.0m);
        order.Items.Should().HaveCount(2);
    }

    [Fact]
    public void SetTable_Should_UpdateTableId()
    {
        // Arrange
        var order = new Order(1);

        // Act
        order.SetTable(5);

        // Assert
        order.TableId.Should().Be(5);
    }

    [Fact]
    public void MarkAsCreated_Should_Set_CorrectStatus()
    {
        // Arrange
        var order = new Order(1);

        // Act
        order.MarkAsCreated();

        // Assert
        order.Status.Should().Be(OrderStatus.Created);
    }
}
