using Zxcvbn;

namespace Services
{
    public class PasswordsService : IPasswordsService
    {
        private const int WeakestScore = 0;

        public int Post(string password)
        {
            // zxcvbn throws on an empty string, so score it here as the weakest possible password.
            if (string.IsNullOrEmpty(password))
            {
                return WeakestScore;
            }

            return (Zxcvbn.Core.EvaluatePassword(password)).Score;
        }
    }
}
