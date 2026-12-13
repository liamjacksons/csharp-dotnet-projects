using Xunit;
public class UserControllerTests {
    [Fact]
    public void Get_ReturnsUsers() {
        var ctrl = new UserController();
        var result = ctrl.Get();
        Assert.NotNull(result);
    }
}
