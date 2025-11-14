using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace RequestExecutionService.Logging
{
    public static class SecretMasker
    {
        private static readonly List<string> TokenKeys = new() { "Authorization", "X-Api-Key", "Token", "Secret" };
        private static readonly Regex TokenRegex = new(@"(Bearer|ApiKey|Token|Secret) [A-Za-z0-9\-_.]+", RegexOptions.IgnoreCase);

        public static Dictionary<string, string> MaskHeaders(Dictionary<string, string> headers)
        {
            var masked = new Dictionary<string, string>();
            foreach (var kvp in headers)
            {
                if (TokenKeys.Exists(k => kvp.Key.Contains(k, System.StringComparison.OrdinalIgnoreCase)))
                    masked[kvp.Key] = "***MASKED***";
                else
                    masked[kvp.Key] = TokenRegex.Replace(kvp.Value, "***MASKED***");
            }
            return masked;
        }
    }
}
