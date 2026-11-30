using Resultron.Sample.Errors;
using Resultron.Sample.Models;

namespace Resultron.Sample.Repositories;

public sealed class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<Guid, User> _store = [];

    public Task<Result<User>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var existingUser = _store.TryGetValue(id, out var user)
            ? Result<User>.Success(user)
            : Result<User>.Failure(UserErrors.NotFound(id));

        return Task.FromResult(existingUser);
    }

    public Task<Result<List<User>>> GetAllAsync(
        CancellationToken cancellationToken = default)
            => Task.FromResult(Result<List<User>>.Success(_store.Values.ToList()));

    public Task<Result<User>> AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        _store[user.Id] = user;

        return Task.FromResult(Result<User>.Success(user));
    }

    public Task<Result<User>> UpdateAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        if (!_store.ContainsKey(user.Id))
            return Task.FromResult(Result<User>.Failure(UserErrors.NotFound(user.Id)));

        _store[user.Id] = user;

        return Task.FromResult(Result<User>.Success(user));
    }

    public Task<Result> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        if (!_store.ContainsKey(id))
            return Task.FromResult(Result.Failure(UserErrors.NotFound(id)));

        _store.Remove(id);

        return Task.FromResult(Result.Success());
    }

    public Task<bool> IsEmailExistsAsync(
        string email,
        CancellationToken cancellationToken = default)
            => Task.FromResult(_store.Values.Any(u => u.Email == email));
}
