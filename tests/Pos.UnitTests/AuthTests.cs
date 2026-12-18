using FluentAssertions;
using Pos.Identity.Infrastructure;
using Xunit;
namespace Pos.UnitTests;
public class AuthTests {
 [Fact] public void Password_hash_is_not_plaintext_and_verifies() { var h=new PasswordHasher(); var encoded=h.Hash("correct horse battery staple"); encoded.Should().NotContain("correct"); h.Verify("correct horse battery staple",encoded).Should().BeTrue(); h.Verify("wrong password",encoded).Should().BeFalse(); }
 [Fact] public void Password_hashes_use_unique_salts() { var h=new PasswordHasher(); h.Hash("same password").Should().NotBe(h.Hash("same password")); }
}
