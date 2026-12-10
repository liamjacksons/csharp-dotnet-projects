using System.Collections.Generic;
public class UserService {
    private readonly UserRepository _repo;
    public UserService(UserRepository repo) => _repo = repo;
    public IEnumerable<User> GetUsers() => _repo.All();
}
