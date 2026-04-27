using Minimal.Common.Exceptions;

namespace Minimal.Domain.Entities;

public class User
{
    public int Id { get; private set; }
    public string Name { get; private set; }

    public User(string name)
    {
        ChangeName(name);
    }

    public void ChangeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessException("Invalid name");

        Name = name;
    }
}