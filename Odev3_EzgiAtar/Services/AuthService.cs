using Firebase.Auth;
using Firebase.Auth.Providers; // Important for v4+
using System.Threading.Tasks;

namespace Odev3_EzgiAtar.Services
{
    public class AuthService
    {
        // Paste your API Key here
        private const string ApiKey = "AIzaSyCL0H6HoeOq3BQLhRaXov3imcoHpwpyOc0";
        private const string AuthDomain = "ezgiatar-6f1d7.firebaseapp.com"; // Get this from Firebase Console -> Project Settings -> General

        private readonly FirebaseAuthClient _authClient;

        public AuthService()
        {
            var config = new FirebaseAuthConfig
            {
                ApiKey = ApiKey,
                AuthDomain = AuthDomain,
                Providers = new FirebaseAuthProvider[]
                {
                    // This enables Email/Password login
                    new EmailProvider()
                }
            };

            _authClient = new FirebaseAuthClient(config);
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            try
            {
                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
                // Return the Token ID to confirm login
                return await userCredential.User.GetIdTokenAsync();
            }
            catch
            {
                return null; // Login failed
            }
        }

        public async Task<string> RegisterAsync(string email, string password, string username)
        {
            try
            {
                var userCredential = await _authClient.CreateUserWithEmailAndPasswordAsync(email, password, username);
                return "Basarili"; // İşlem başarılı
            }
            catch (FirebaseAuthException ex)
            {
                // Firebase'den gelen gerçek hatayı döndür
                return $"Firebase Hatası: {ex.Reason}";
            }
            catch (Exception ex)
            {
                // Genel bir hata varsa onu döndür
                return $"Hata: {ex.Message}";
            }
        }
    }
}