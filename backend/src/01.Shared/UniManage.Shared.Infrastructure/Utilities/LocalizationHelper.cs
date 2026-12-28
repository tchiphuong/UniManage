using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

namespace UniManage.Shared.Infrastructure.Utilities
{
    /// <summary>
    /// Utility for resolving localized entity names and properties with dynamic multi-language support.
    /// Provides reflection-based property resolution with high-performance caching and flexible fallback chains.
    /// Supports seamless scaling for 10+ languages without modifying individual query handlers.
    /// </summary>
    public static class LocalizationHelper
    {
        // Cache PropertyInfo lookups for high performance (zero reflection overhead on subsequent calls)
        private static readonly ConcurrentDictionary<(Type EntityType, string PropertyName), PropertyInfo?> PropertyCache = new();

        /// <summary>
        /// Default system culture code
        /// </summary>
        public const string DefaultLanguage = "vi";

        /// <summary>
        /// International fallback culture code
        /// </summary>
        public const string InternationalFallbackLanguage = "en";

        /// <summary>
        /// Normalizes raw language string (e.g., "vi-VN" -> "vi", "en-US" -> "en", "ja-JP" -> "ja")
        /// </summary>
        /// <param name="language">Language code or culture name</param>
        /// <returns>Normalized two-letter language code or lower-case tag</returns>
        public static string NormalizeLanguage(string? language)
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                // Fallback to CurrentUICulture if available, otherwise default
                var currentCulture = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                return string.IsNullOrWhiteSpace(currentCulture) ? DefaultLanguage : currentCulture.ToLowerInvariant();
            }

            var clean = language.Trim().ToLowerInvariant();

            // Extract primary language tag if hyphen or underscore exists (e.g., "en-US" -> "en", "ja-JP" -> "ja")
            if (clean.Contains('-'))
            {
                return clean.Split('-')[0];
            }
            if (clean.Contains('_'))
            {
                return clean.Split('_')[0];
            }

            return clean;
        }

        /// <summary>
        /// Gets the localized name of an entity dynamically based on the requested language.
        /// Searches for matching language properties (e.g. NameJa, NameKo, NameEn, NameVi)
        /// with an international fallback chain (Requested -> English -> Vietnamese -> Default).
        /// </summary>
        /// <param name="entity">Source entity object</param>
        /// <param name="language">Requested language code (e.g., "en", "vi", "ja", "ko")</param>
        /// <param name="basePropertyName">Base property name prefix (default is "Name")</param>
        /// <returns>Resolved localized name string</returns>
        public static string GetLocalizedName(this object? entity, string? language, string basePropertyName = "Name")
        {
            if (entity == null)
            {
                return string.Empty;
            }

            var lang = NormalizeLanguage(language);
            var entityType = entity.GetType();

            // 1. Try requested language (e.g. "NameJa", "NameKo", "NameEn", "NameVi")
            var requestedPropertyName = $"{basePropertyName}{ToTitleCase(lang)}";
            var requestedValue = GetPropertyValue(entity, entityType, requestedPropertyName);
            if (!string.IsNullOrWhiteSpace(requestedValue))
            {
                return requestedValue;
            }

            // 2. If requested is not English, fallback to English as international standard (e.g. "NameEn")
            if (lang != InternationalFallbackLanguage)
            {
                var enPropertyName = $"{basePropertyName}{ToTitleCase(InternationalFallbackLanguage)}";
                var enValue = GetPropertyValue(entity, entityType, enPropertyName);
                if (!string.IsNullOrWhiteSpace(enValue))
                {
                    return enValue;
                }
            }

            // 3. Fallback to Vietnamese as primary base system language (e.g. "NameVi")
            if (lang != DefaultLanguage)
            {
                var viPropertyName = $"{basePropertyName}{ToTitleCase(DefaultLanguage)}";
                var viValue = GetPropertyValue(entity, entityType, viPropertyName);
                if (!string.IsNullOrWhiteSpace(viValue))
                {
                    return viValue;
                }
            }

            // 4. Fallback to neutral base property name (e.g. "Name", "Title")
            var baseValue = GetPropertyValue(entity, entityType, basePropertyName);
            if (!string.IsNullOrWhiteSpace(baseValue))
            {
                return baseValue;
            }

            return string.Empty;
        }

        /// <summary>
        /// Resolves localized string value with dynamic fallback support without requiring an entity instance.
        /// </summary>
        /// <param name="language">Requested language code</param>
        /// <param name="nameVi">Vietnamese name</param>
        /// <param name="nameEn">English name</param>
        /// <param name="additionalLanguages">Optional dictionary of additional languages (e.g. ["ja"] => "...", ["ko"] => "...")</param>
        /// <returns>Resolved localized string</returns>
        public static string ResolveLocalizedName(
            string? language,
            string? nameVi,
            string? nameEn = null,
            IReadOnlyDictionary<string, string?>? additionalLanguages = null)
        {
            var lang = NormalizeLanguage(language);

            // 1. Check additional dynamic languages if provided
            if (additionalLanguages != null &&
                additionalLanguages.TryGetValue(lang, out var specificValue) &&
                !string.IsNullOrWhiteSpace(specificValue))
            {
                return specificValue;
            }

            // 2. Direct language matching
            if (lang == "en")
            {
                return !string.IsNullOrWhiteSpace(nameEn) ? nameEn : (nameVi ?? string.Empty);
            }

            if (lang == "vi")
            {
                return !string.IsNullOrWhiteSpace(nameVi) ? nameVi : (nameEn ?? string.Empty);
            }

            // 3. Any other language falls back to English first, then Vietnamese
            if (!string.IsNullOrWhiteSpace(nameEn))
            {
                return nameEn;
            }

            return nameVi ?? string.Empty;
        }

        /// <summary>
        /// Retrieves string value of a property using cached reflection
        /// </summary>
        private static string? GetPropertyValue(object entity, Type entityType, string propertyName)
        {
            var prop = PropertyCache.GetOrAdd((entityType, propertyName), key =>
                key.EntityType.GetProperty(key.PropertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase));

            if (prop == null)
            {
                return null;
            }

            var val = prop.GetValue(entity);
            return val?.ToString();
        }

        /// <summary>
        /// Converts language code to PascalCase suffix (e.g. "vi" -> "Vi", "en" -> "En", "ja" -> "Ja", "zh" -> "Zh")
        /// </summary>
        private static string ToTitleCase(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            if (input.Length == 1)
            {
                return input.ToUpperInvariant();
            }

            return char.ToUpperInvariant(input[0]) + input.Substring(1).ToLowerInvariant();
        }
    }
}
