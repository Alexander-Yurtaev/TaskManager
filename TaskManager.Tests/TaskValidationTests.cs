using FluentAssertions;
using System.ComponentModel.DataAnnotations;
using TaskManager.Data.Entities;

namespace TaskManager.Tests;

public class TaskValidationTests
{
    [Fact]
    public void TitleIsRequired()
    {
        // Arrange
        var entity = new TaskItem();

        // Act
        var act = () => Validator.ValidateObject(
            entity,
            new ValidationContext(entity),
            validateAllProperties: true);

        // Assert
        act.Should()
            .Throw<ValidationException>(
                "У задачи заголовк обязателен");
    }
}