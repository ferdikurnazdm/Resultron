using System;
using FluentAssertions;
using Resultron;
using Resultron.FluentAssertions;

namespace Snippets.Resultron.FluentAssertions;

public static class HaveValueSnippets
{
    // Generic Result<T>

    public static void HaveValue()
    {
        // Arrange
        Result<int> result = Result<int>.Success(42);

        // Assert
        result.Should().HaveValue();
    }

    public static void HaveValueWithReason()
    {
        // Arrange
        Result<int> result = Result<int>.Success(42);

        // Assert
        result.Should().HaveValue(
            because: "the operation should return a valid value");
    }

    public static void HaveValueWithExpectedValue()
    {
        // Arrange
        Result<int> result = Result<int>.Success(42);

        // Assert
        result.Should().HaveValue(
            expectedValue: 42);
    }

    public static void HaveValueWithExpectedValueAndReason()
    {
        // Arrange
        int userId = 1;

        Result<int> result = Result<int>.Success(userId);

        // Assert
        result.Should().HaveValue(
            expectedValue: userId,
            because: "user ID {0} should be returned successfully",
            becauseArgs: userId);
    }

    public static void HaveValueWithValueAssertion()
    {
        // Arrange
        Result<string> result = Result<string>.Success(
            "Operation completed.");

        // Assert
        result.Should().HaveValue(
            valueAssertion: value =>
                value.Should().StartWith("Operation"));
    }

    public static void HaveValueWithValueAssertionAndReason()
    {
        // Arrange
        int minimumValue = 10;

        Result<int> result = Result<int>.Success(42);

        // Assert
        result.Should().HaveValue(
            valueAssertion: value =>
                value.Should().BeGreaterThan(minimumValue),
            because: "the result value should be greater than {0}",
            becauseArgs: minimumValue);
    }
}
