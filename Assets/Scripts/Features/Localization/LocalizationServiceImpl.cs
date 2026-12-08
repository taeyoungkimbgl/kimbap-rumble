using System;
using System.Collections.Generic;
using System.IO;
using Mono.Data.Sqlite;
using seiko.framework.bases.utils;
using UnityEngine;

namespace Scripts.Features.Localization
{
    public sealed class LocalizationServiceImpl : ILocalizationService
    {
        const string DatabaseFileName = "localization.db";
        const string LanguagePreferenceKey = "Localization.Language";
        const string EnglishLanguageCode = "en";
        const string KoreanLanguageCode = "ko";

        Dictionary<string, string> _texts;

        public bool IsInitialized => _texts != null;

        public void Initialize(string streamingAssetsPath)
        {
            MessageUtil.InstallMessageFile();

            if (PlayerPrefs.HasKey(LanguagePreferenceKey))
            {
                var savedLanguageCode = PlayerPrefs.GetString(LanguagePreferenceKey);
                _texts = ReadTexts(streamingAssetsPath, savedLanguageCode);
                return;
            }

            var languageCode = Application.systemLanguage == SystemLanguage.Korean
                ? KoreanLanguageCode
                : EnglishLanguageCode;
            var texts = ReadTexts(streamingAssetsPath, languageCode);
            PlayerPrefs.SetString(LanguagePreferenceKey, languageCode);
            PlayerPrefs.Save();
            _texts = texts;
        }

        static Dictionary<string, string> ReadTexts(string streamingAssetsPath, string languageCode)
        {
            var databasePath = Path.Combine(streamingAssetsPath, "database", DatabaseFileName);
            var connectionString = new SqliteConnectionStringBuilder
            {
                DataSource = databasePath,
                ReadOnly = true,
                FailIfMissing = true
            };

            var texts = new Dictionary<string, string>(StringComparer.Ordinal);
            using var connection = new SqliteConnection(connectionString.ToString());
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT key, en, ko FROM ui_text";
            using var reader = command.ExecuteReader();
            var useKorean = languageCode == KoreanLanguageCode;
            while (reader.Read())
            {
                var key = reader.GetString(0);
                var english = reader.IsDBNull(1) ? null : reader.GetString(1);
                if (string.IsNullOrWhiteSpace(english))
                    throw new InvalidDataException($"Missing English text for '{key}'.");

                var korean = reader.IsDBNull(2) ? null : reader.GetString(2);
                var text = useKorean && !string.IsNullOrWhiteSpace(korean)
                    ? korean
                    : english;
                texts.Add(key, text);
            }

            foreach (var key in LocalizationKeys.Required)
            {
                if (!texts.ContainsKey(key))
                    throw new InvalidDataException($"Missing required localization key '{key}'.");
            }

            return texts;
        }

        public string GetText(string key)
        {
            if (_texts == null)
                throw new InvalidOperationException("Localization has not been initialized.");

            return _texts[key];
        }
    }
}
