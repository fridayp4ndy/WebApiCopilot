using WebApiCopilot.Models;

namespace WebApiCopilot.Services;

public sealed class UserStore
{
    private readonly List<User> _users = new();

    public UserStore()
    {
        _users.Add(new User
        {
            Id = Guid.NewGuid(),
            FirstName = "Alex",
            LastName = "Morgan",
            Email = "alex.morgan@techhive.local",
            Role = "HR",
            CreatedAt = DateTime.UtcNow,
        });
    }

    public IEnumerable<User> GetAll() => _users;

    public User? GetById(Guid id) => _users.FirstOrDefault(user => user.Id == id);

    public User Add(User user)
    {
        _users.Add(user);
        return user;
    }

    public User? Update(Guid id, UpdateUserRequest request)
    {
        var user = GetById(id);
        if (user is null)
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(request.FirstName))
        {
            user.FirstName = request.FirstName;
        }

        if (!string.IsNullOrWhiteSpace(request.LastName))
        {
            user.LastName = request.LastName;
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            user.Email = request.Email;
        }

        if (!string.IsNullOrWhiteSpace(request.Role))
        {
            user.Role = request.Role;
        }

        return user;
    }

    public bool Delete(Guid id)
    {
        var user = GetById(id);
        return user is not null && _users.Remove(user);
    }
}
