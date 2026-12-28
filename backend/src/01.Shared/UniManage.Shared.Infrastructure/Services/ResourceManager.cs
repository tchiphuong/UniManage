using UniManage.Shared.Infrastructure.Database;
using Dapper;
using System.Collections;
using System.Globalization;
using UniManage.Shared.Infrastructure.Constant;
using UniManage.Shared.Domain.Interfaces;
using UniManage.Shared.Domain.Models.Resources;
using UniManage.Shared.Infrastructure.Utilities;

namespace UniManage.Shared.Infrastructure.Services
{
    /// <summary>
    /// Qu?n l� t�i nguy�n da ng�n ng? (Localization) t? Database SQL Server.
    /// H? tr? n?p d? li?u v�o b? nh? d?m (Hashtable) v� t? d?ng d?ch n?u thi?u t�i nguy�n.
    /// </summary>
    public class ResourceManager
    {
        private Hashtable? _Table;

        /// <summary>
        /// L?y gi� tr? van b?n c?a m?t t�i nguy�n d?a tr�n m� kh�a v� ng�n ng?.
        /// </summary>
        public string GetString(string resourceName, CultureInfo? culture = null)
        {
            if (_Table == null || _Table.Count == 0)
            {
                SetResourceStore();
            }

            var langCode = (culture ?? Thread.CurrentThread.CurrentUICulture).Name;

            if (_Table == null || !_Table.ContainsKey(langCode)) return string.Empty;

            var tbResource = _Table[langCode] as Hashtable;
            if (tbResource == null) return string.Empty;

            var langData = tbResource[resourceName]?.ToString();

            if (!string.IsNullOrEmpty(langData))
            {
                return langData;
            }

            // N?u kh�ng t�m th?y, th?c hi?n d?ch t? ng�n ng? m?c d?nh
            langData = TranslateResource(resourceName, langCode);

            return langData ?? string.Empty;
        }

        /// <summary>
        /// L?y to�n b? danh s�ch t�i nguy�n cho m?t ng�n ng? c? th?.
        /// </summary>
        public Dictionary<string, string?> GetResources(CultureInfo? culture = null)
        {
            if (_Table == null || _Table.Count == 0)
            {
                SetResourceStore();
            }

            var langCode = (culture ?? Thread.CurrentThread.CurrentUICulture).Name;

            if (_Table == null || !_Table.ContainsKey(langCode)) return new Dictionary<string, string?>();

            string defaultLang = GetDefaultLanguage();

            if (!_Table.ContainsKey(defaultLang)) return new Dictionary<string, string?>();

            var defaultResources = _Table[defaultLang] as Hashtable;
            var currentResources = _Table[langCode] as Hashtable;

            if (defaultResources == null || currentResources == null)
                return new Dictionary<string, string?>();

            var result = new Dictionary<string, string?>();

            foreach (DictionaryEntry entry in defaultResources)
            {
                var key = entry.Key?.ToString();
                if (string.IsNullOrEmpty(key)) continue;

                var value = currentResources[key]?.ToString();
                if (string.IsNullOrEmpty(value))
                {
                    value = TranslateResource(key, langCode);
                }

                result[key] = value;
            }

            return result.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value);
        }

        /// <summary>
        /// N?p d? li?u t�i nguy�n t? b?ng SyResources v�o b? nh? d?m.
        /// </summary>
        public void SetResourceStore()
        {
            _Table = new Hashtable();
            var lstDataResource = new List<ResourceModel>();

            using (DbContext dbContext = new DbContext())
            {
                var languageDefault = GetDefaultLanguage();
                if (!string.IsNullOrEmpty(languageDefault))
                {
                    var sql = $@"
                        SELECT 
                            language.LanguageCode   AS {nameof(ResourceModel.LanguageCode)},
                            resource.ResourceKey    AS {nameof(ResourceModel.Name)},
                            resource.ResourceValue  AS {nameof(ResourceModel.Value)}
                        FROM SyLanguages language
                        LEFT JOIN SyResources resource ON language.LanguageCode = resource.LanguageCode
                        ORDER BY resource.ResourceKey";

                    lstDataResource = dbContext.QueryAsync<ResourceModel>(sql, new { defaultLang = languageDefault }).GetAwaiter().GetResult().ToList();
                }
            }

            if (lstDataResource.Any())
            {
                var grpCountry = lstDataResource.GroupBy(x => x.LanguageCode).ToList();

                foreach (var country in grpCountry)
                {
                    Hashtable resourceData = new Hashtable();
                    foreach (var resource in country.ToList())
                    {
                        if (!string.IsNullOrEmpty(resource.Name) && !resourceData.ContainsKey(resource.Name))
                        {
                            resourceData.Add(resource.Name, resource.Value);
                        }
                    }

                    _Table.Add(country.Key, resourceData);
                }
            }
        }

        /// <summary>
        /// L?y m� ng�n ng? m?c d?nh c?a h? th?ng (IsDefault = 1).
        /// </summary>
        public static string GetDefaultLanguage()
        {
            using (DbContext dbContext = new DbContext())
            {
                return dbContext.QueryFirstOrDefaultAsync<string>("SELECT LanguageCode FROM SyLanguages WHERE IsDefault = 1").GetAwaiter().GetResult() ?? string.Empty;
            }
        }

        /// <summary>
        /// Th?c hi?n d?ch t�i nguy�n b?ng TranslateHelper v� luu k?t qu? v�o Database.
        /// </summary>
        private string TranslateResource(string resourceName, string langShortName)
        {
            string translatedData = string.Empty;
            var defaultLang = GetDefaultLanguage();
            
            if (!string.IsNullOrEmpty(defaultLang) && _Table != null && _Table.ContainsKey(defaultLang))
            {
                var defaultTable = _Table[defaultLang] as Hashtable; string defaultData = defaultTable?[resourceName]?.ToString() ?? string.Empty; if (string.IsNullOrEmpty(defaultData)) return string.Empty;
                translatedData = TranslateHelper.TranslateTextAsync(defaultData, langShortName).Result ?? string.Empty;
                
                if (!string.IsNullOrEmpty(translatedData))
                {
                    using (DbContext dbContext = new DbContext())
                    {
                        string checkSql = "SELECT COUNT(1) FROM SyResources WHERE LanguageCode = @LanguageCode AND ResourceKey = @ResourceKey";
                        var exists = dbContext.ExecuteScalarAsync<int>(checkSql, new { LanguageCode = langShortName, ResourceKey = resourceName }).GetAwaiter().GetResult();

                        if (exists == 0)
                        {
                            string insertSql = @"
                                INSERT INTO SyResources (ResourceKey, ResourceValue, SourceLanguage, LanguageCode, CreatedBy, CreatedAt, UpdatedBy, UpdatedAt)
                                VALUES (@ResourceKey, @ResourceValue, @SourceLanguage, @LanguageCode, @CreatedBy, @CreatedAt, @UpdatedBy, @UpdatedAt)";

                            var now = DateTimeHelper.Now;
                            dbContext.ExecuteAsync(insertSql, new
                            {
                                ResourceKey = resourceName,
                                ResourceValue = translatedData,
                                SourceLanguage = defaultLang,
                                LanguageCode = langShortName,
                                CreatedBy = CoreConstant.SystemUser,
                                CreatedAt = now,
                                UpdatedBy = CoreConstant.SystemUser,
                                UpdatedAt = now
                            }).GetAwaiter().GetResult();
                        }
                    }
                }
            }
            return translatedData;
        }
    }
}





