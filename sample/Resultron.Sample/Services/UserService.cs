using Resultron.Sample.Errors;
using Resultron.Sample.Models;
using Resultron.Sample.Repositories;

namespace Resultron.Sample.Services;

public sealed class UserService
{
    private readonly IUserRepository _repository;

    public UserService(IUserRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repository = repository;
    }

    public async Task<Result<User>> CreateAsync(
        string name,
        string email)
    {
        return await ValidateName(name)
            .Bind(() => ValidateEmail(email))
            .BindAsync(() => CheckEmailUniquenessAsync(email))
            .BindAsync<User>(() => SaveUserAsync(name, email));
    }

    public Task<Result<User>> GetByIdAsync(Guid id)
        => _repository.GetByIdAsync(id);

    public Task<Result<List<User>>> GetAllAsync()
        => _repository.GetAllAsync();

    public async Task<Result<User>> UpdateNameAsync(
        Guid id,
        string newName)
    {
        var validationResult = ValidateName(newName);

        if (validationResult.IsFailure)
            return Result<User>.Failure(UserErrors.InvalidName);

        var userResult = await _repository.GetByIdAsync(id);

        if (userResult.IsFailure)
            return userResult;

        var user = userResult.Value;

        var updatedUser = new User(
            user.Id,
            newName,
            user.Email,
            user.CreatedAt);

        return await _repository.UpdateAsync(updatedUser);
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var result = await _repository.GetByIdAsync(id);

        return await result.BindAsync(
            user => _repository.DeleteAsync(user.Id));
    }

    // --- Private helpers ---

    private static Result ValidateName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) &&
               name.Length >= 2
            ? Result.Success()
            : Result.Failure(UserErrors.InvalidName);
    }

    private static Result ValidateEmail(string email)
    {
        return !string.IsNullOrWhiteSpace(email) &&
               email.Contains('@')
            ? Result.Success()
            : Result.Failure(UserErrors.InvalidEmail);
    }

    private async Task<Result> CheckEmailUniquenessAsync(
        string email)
    {
        return await _repository.IsEmailExistsAsync(email)
            ? Result.Failure(
                UserErrors.EmailAlreadyExists(email))
            : Result.Success();
    }

    private Task<Result<User>> SaveUserAsync(
        string name,
        string email)
    {
        var user = new User(
            Guid.NewGuid(),
            name,
            email,
            DateTime.UtcNow);

        return _repository.AddAsync(user);
    }
}
