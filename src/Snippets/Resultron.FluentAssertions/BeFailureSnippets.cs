using System;
using Resultron;
using FluentAssertions;
using Resultron.FluentAssertions;

namespace Snippets.Resultron.FluentAssertions;

public static class BeFailureSnippets
{
    // Non-Generic Result

    public static void BeFailure()
    {
        // Arrange
        Result result = Result.Failure(new Error(
            Code: "Code",
            Description: "Description"));

        // Assert
        result.Should().BeFailure();
    }

    public static void BeFailureWithReason()
    {
        // Arrange
        Result result = Result.Failure(new Error(
            Code: "InvalidOperation",
            Description: "Invalid operation."));

        // Assert
        result.Should().BeFailure(
            "the operation should fail when the input is invalid");
    }

    public static void BeFailureWithFormattedReason()
    {
        // Arrange
        int userId = -1;

        Result result = Result.Failure(new Error(
            Code: "InvalidUserId",
            Description: "Invalid user ID."));

        // Assert
        result.Should().BeFailure(
            "user ID {0} should not be accepted",
            userId);
    }

    // Generic Result<T>

    public static void GenericBeFailure()
    {
        // Arrange
        Result<int> result = Result<int>.Failure(new Error(
            Code: "Code",
            Description: "Description"));

        // Assert
        result.Should().BeFailure();
    }

    public static void GenericBeFailureWithReason()
    {
        // Arrange
        Result<string> result = Result<string>.Failure(new Error(
            Code: "InvalidOperation",
            Description: "Invalid operation."));

        // Assert
        result.Should().BeFailure(
            "the operation should fail when the input is invalid");
    }

    public static void GenericBeFailureWithFormattedReason()
    {
        // Arrange
        int userId = -1;

        Result<int> result = Result<int>.Failure(new Error(
            Code: "InvalidUserId",
            Description: "Invalid user ID."));

        // Assert
        result.Should().BeFailure(
            "user ID {0} should not be accepted",
            userId);
    }
}