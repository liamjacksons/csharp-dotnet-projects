using System.Collections.Generic;
public interface IUserRepository {
    void Add(User u);
    IEnumerable<User> All();
}
