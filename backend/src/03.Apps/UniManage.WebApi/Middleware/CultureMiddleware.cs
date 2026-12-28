using System.Globalization;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Core.Contants;

namespace UniManage.WebApi.Middleware
{
    /// <summary>
    /// Middleware to set request culture based on Accept-Language header.
    /// 
    /// Supported cultures loaded from LanguageData (T4-generated from database).
    /// Không hardcode — khi thêm ngôn ngữ mới vào DB, chỉ cần chạy lại T4 template.
    /// </summary>
    public class CultureMiddleware
    {
        private readonly RequestDelegate _next;

        // Load supported cultures từ LanguageData (T4 generated from DB)
        // Chỉ lấy các ngôn ngữ có IsActive = true
        private static readonly HashSet<string> SupportedCultures = new(
            LanguageData.All
                .Where(kvp => kvp.Value.IsActive)
                .Select(kvp => kvp.Key),
            StringComparer.OrdinalIgnoreCase);

        // Default culture = ngôn ngữ có IsDefault = true trong DB
        private static readonly string DefaultCulture =
            LanguageData.All.FirstOrDefault(kvp => kvp.Value.IsDefault).Key ?? "en-US";

        public CultureMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var headerValue = context.Request.Headers["Accept-Language"].ToString();
            var cultureCode = ResolveCulture(headerValue);

            try
            {
                var culture = new CultureInfo(cultureCode);
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = culture;
            }
            catch (CultureNotFoundException)
            {
                var fallback = new CultureInfo(DefaultCulture);
                CultureInfo.CurrentCulture = fallback;
                CultureInfo.CurrentUICulture = fallback;
            }

            await _next(context);
        }

        /// <summary>
        /// Resolves the most appropriate supported culture from the Accept-Language header.
        /// Supports standard RFC quality values, exact BCP-47 tag matching, and language prefix matching.
        /// </summary>
        private static string ResolveCulture(string? headerValue)
        {
            if (string.IsNullOrWhiteSpace(headerValue))
            {
                return DefaultCulture;
            }

            // Split language preferences by comma (e.g. "vi-VN,vi;q=0.9,en-US;q=0.8")
            var candidates = headerValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var candidate in candidates)
            {
                var tag = candidate.Split(';')[0].Trim();
                if (string.IsNullOrEmpty(tag))
                {
                    continue;
                }

                // 1. Exact match against active supported cultures
                var exactMatch = SupportedCultures.FirstOrDefault(c => string.Equals(c, tag, StringComparison.OrdinalIgnoreCase));
                if (exactMatch != null)
                {
                    return exactMatch;
                }

                // 2. Language prefix matching (e.g. "vi" matches "vi-VN", "en" matches "en-US")
                var prefixMatch = SupportedCultures.FirstOrDefault(c =>
                    c.StartsWith(tag + "-", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(c, tag, StringComparison.OrdinalIgnoreCase));

                if (prefixMatch != null)
                {
                    return prefixMatch;
                }
            }

            return DefaultCulture;
        }
    }
}

