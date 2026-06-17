using FirebaseAdmin;
using FirebaseAdmin.Auth;
using Google.Apis.Auth.OAuth2;

namespace TaxiConnectSA.Services
{
    public class FirebaseAuthService
    {
        public async Task<string> RegisterUser(string email, string password)
        {
            var userArgs = new UserRecordArgs()
            {
                Email = email,
                Password = password,
                EmailVerified = false,
                Disabled = false
            };

            var user = await FirebaseAuth.DefaultInstance.CreateUserAsync(userArgs);
            return user.Uid;
        }

        public async Task<UserRecord> GetUserByEmail(string email)
        {
            return await FirebaseAuth.DefaultInstance.GetUserByEmailAsync(email);
        }
    }
}