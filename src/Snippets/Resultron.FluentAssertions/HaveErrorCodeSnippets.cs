using System;
using FluentAssertions;
using Resultron;
using Resultron.FluentAssertions;

namespace Snippets.Resultron.FluentAssertions;

public static class HaveErrorCodeSnippets
{
    // Non-Generic Result

    public static void HaveErrorCode()
    {
        // Arrange
        Result result = Result.Failure(new Error(
            Code: "Code",
            Description: "Description"));

        // Assert
        result.Should().HaveErrorCode("Code");
    }

    public static void HaveErrorCodeWithReason()
    {
        // Arrange
        Result result = Result.Failure(new Error(
            Code: "InvalidOperation",
            Description: "Invalid operation."));

        // Assert
        result.Should().HaveErrorCode(
            "InvalidOperation",
            "the operation should fail with the expected error code");
    }

    public static void HaveErrorCodeWithFormattedReason()
    {
        // Arrange
        int userId = -1;

        Result result = Result.Failure(new Error(
            Code: "InvalidUserId",
            Description: "Invalid user ID."));

        // Assert
        result.Should().HaveErrorCode(
            "InvalidUserId",
            "user ID {0} should produce the expected error code",
            userId);
    }

    // Generic Result<T>

    public static void GenericHaveErrorCode()
    {
        // Arrange
        Result<int> result = Result<int>.Failure(new Error(
            Code: "Code",
            Description: "Description"));

        // Assert
        result.Should().HaveErrorCode("Code");
    }

    public static void GenericHaveErrorCodeWithReason()
    {
        // Arrange
        Result<string> result = Result<string>.Failure(new Error(
            Code: "InvalidOperation",
            Description: "Invalid operation."));

        // Assert
        result.Should().HaveErrorCode(
            "InvalidOperation",
            "the operation should fail with the expected error code");
    }

    public static void GenericHaveErrorCodeWithFormattedReason()
    {
        // Arrange
        int userId = -1;

        Result<int> result = Result<int>.Failure(new Error(
            Code: "InvalidUserId",
            Description: "Invalid user ID."));

        // Assert
        result.Should().HaveErrorCode(
            "InvalidUserId",
            "user ID {0} should produce the expected error code",
            userId);
    }
}
