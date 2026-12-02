using Automoyka.Core;

namespace Automoyka.Tests.Core;

public class PasswordHasherTests
{
    [Fact]
    public void Hash_And_Verify_Returns_True_For_Correct_Password()
    {
        var hash = PasswordHasher.Hash("admin123");

        Assert.True(PasswordHasher.Verify("admin123", hash));
    }

    [Fact]
    public void Verify_Returns_False_For_Wrong_Password()
    {
        var hash = PasswordHasher.Hash("admin123");

        Assert.False(PasswordHasher.Verify("wrong-password", hash));
    }

    [Fact]
    public void Hash_Produces_Different_Values_For_Same_Password()
    {
        var first = PasswordHasher.Hash("admin123");
        var second = PasswordHasher.Hash("admin123");

        Assert.NotEqual(first, second);
        Assert.True(PasswordHasher.Verify("admin123", first));
        Assert.True(PasswordHasher.Verify("admin123", second));
    }

    [Fact]
    public void Verify_Returns_False_For_Malformed_Hash()
    {
        Assert.False(PasswordHasher.Verify("admin123", "not-a-valid-hash"));
        Assert.False(PasswordHasher.Verify("admin123", string.Empty));
    }

    [Fact]
    public void Verify_Returns_False_For_Empty_Password()
    {
        var hash = PasswordHasher.Hash("admin123");

        Assert.False(PasswordHasher.Verify(string.Empty, hash));
    }

    [Fact]
    public void Hash_Throws_For_Empty_Password()
    {
        Assert.Throws<ArgumentException>(() => PasswordHasher.Hash(string.Empty));
    }

    [Fact]
    public void Hash_Does_Not_Contain_Plaintext_Password()
    {
        const string password = "admin123";

        var hash = PasswordHasher.Hash(password);

        Assert.DoesNotContain(password, hash);
    }
}
