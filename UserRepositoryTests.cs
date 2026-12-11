using Xunit;
public class UserRepositoryTests {
    [Fact]
    public void Add_StoresUser() {
        var repo = new UserRepository();
        repo.Add(new User { Id = 1, Name = "Alice" });
        Assert.Single(repo.All());
    }
}
