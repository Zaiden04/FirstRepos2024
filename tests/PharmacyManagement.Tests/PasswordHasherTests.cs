using PharmacyManagement.Security;
using Xunit;

namespace PharmacyManagement.Tests
{
    public class PasswordHasherTests
    {
        [Fact]
        public void Hash_then_Verify_accepts_the_same_password()
        {
            string stored = PasswordHasher.Hash("Secret#2024");

            Assert.True(PasswordHasher.Verify("Secret#2024", stored));
        }

        [Fact]
        public void Hash_has_the_documented_format()
        {
            string[] parts = PasswordHasher.Hash("Secret#2024").Split('$');

            Assert.Equal(4, parts.Length);
            Assert.Equal("PBKDF2", parts[0]);
            Assert.Equal("100000", parts[1]);
            Assert.Equal(16, Convert.FromBase64String(parts[2]).Length);    // salt
            Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);    // hash
        }

        [Fact]
        public void Hash_does_not_contain_the_password()
        {
            Assert.DoesNotContain("Secret#2024", PasswordHasher.Hash("Secret#2024"));
        }

        [Theory]
        [InlineData("secret#2024")]     // different case
        [InlineData("Secret#2024 ")]    // extra space
        [InlineData("")]
        [InlineData("something else")]
        public void Verify_rejects_a_wrong_password(string wrongPassword)
        {
            string stored = PasswordHasher.Hash("Secret#2024");

            Assert.False(PasswordHasher.Verify(wrongPassword, stored));
        }

        [Fact]
        public void Verify_rejects_a_tampered_hash()
        {
            string stored = PasswordHasher.Hash("Secret#2024");
            string[] parts = stored.Split('$');

            // Change one byte of the hash part.
            byte[] hash = Convert.FromBase64String(parts[3]);
            hash[0] ^= 0xFF;
            string tamperedHash = parts[0] + "$" + parts[1] + "$" + parts[2] + "$" + Convert.ToBase64String(hash);

            // Change one byte of the salt part.
            byte[] salt = Convert.FromBase64String(parts[2]);
            salt[0] ^= 0xFF;
            string tamperedSalt = parts[0] + "$" + parts[1] + "$" + Convert.ToBase64String(salt) + "$" + parts[3];

            Assert.False(PasswordHasher.Verify("Secret#2024", tamperedHash));
            Assert.False(PasswordHasher.Verify("Secret#2024", tamperedSalt));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("not a hash")]
        [InlineData("Secret#2024")]                         // a plain password stored by mistake
        [InlineData("PBKDF2$100000$onlythreeparts")]
        [InlineData("PBKDF2$abc$AAAA$AAAA")]                // iterations is not a number
        [InlineData("PBKDF2$0$AAAA$AAAA")]                  // zero iterations
        [InlineData("PBKDF2$-5$AAAA$AAAA")]
        [InlineData("PBKDF2$100000$***$***")]               // not Base64
        [InlineData("PBKDF2$100000$$")]                     // empty salt and hash
        [InlineData("MD5$100000$AAAA$AAAA")]                // unknown algorithm
        [InlineData("PBKDF2$100000$AAAA$AAAA$extra")]
        public void Verify_returns_false_and_never_throws_for_a_malformed_value(string stored)
        {
            Assert.False(PasswordHasher.Verify("Secret#2024", stored));
        }

        [Fact]
        public void Verify_returns_false_for_a_null_password()
        {
            Assert.False(PasswordHasher.Verify(null, PasswordHasher.Hash("Secret#2024")));
        }

        [Fact]
        public void Two_hashes_of_the_same_password_are_different()
        {
            string first = PasswordHasher.Hash("Secret#2024");
            string second = PasswordHasher.Hash("Secret#2024");

            Assert.NotEqual(first, second);                 // different random salt
            Assert.True(PasswordHasher.Verify("Secret#2024", first));
            Assert.True(PasswordHasher.Verify("Secret#2024", second));
        }

        [Fact]
        public void Hash_throws_for_null()
        {
            Assert.Throws<ArgumentNullException>(() => PasswordHasher.Hash(null));
        }
    }
}
