using System.Collections.Generic;
public class UserRepository {
    private readonly List<User> _users = new();
    public void Add(User u) => _users.Add(u);
    public IEnumerable<User> All() => _users;
}
