using NUnit.Framework;
using TMPro;
using TmpFontPipeline;
using UnityEngine;

namespace Monet5379.Tests
{
    public class LocalizedTextRoleTests
    {
        private const float DefaultFontSize = 20f;
        private const float InitialLineSpacing = 3f;
        private const float InitialCharacterSpacing = 1f;

        private ILocalizationSource _previousSource;
        private LocalizedTextStyleTable _table;
        private GameObject _gameObject;
        private TextMeshProUGUI _text;

        [SetUp]
        public void SetUp()
        {
            _previousSource = LocalizationContext.Source;
            _table = ScriptableObject.CreateInstance<LocalizedTextStyleTable>();
            LocalizationContext.Register(new StubSource(_table));

            _gameObject = new GameObject("Role Text", typeof(RectTransform));
            _text = _gameObject.AddComponent<TextMeshProUGUI>();
            _text.fontSize = DefaultFontSize;
            _text.lineSpacing = InitialLineSpacing;
            _text.characterSpacing = InitialCharacterSpacing;
        }

        [TearDown]
        public void TearDown()
        {
            LocalizationContext.Register(_previousSource);
            Object.DestroyImmediate(_gameObject);
            Object.DestroyImmediate(_table);
        }

        [Test]
        public void Apply_WithRole_AppliesRoleStyle()
        {
            _table.SetRoleStyle(Style(LocalizedTextRole.Title, 36f, FontStyles.Bold, -5f, 2f));
            var binding = new LocalizedTextTypographyBinding { UseRole = true, Role = LocalizedTextRole.Title };

            binding.Apply(_text, DefaultFontSize, 0f, _text);

            Assert.That(_text.fontSize, Is.EqualTo(36f));
            Assert.That(_text.fontStyle, Is.EqualTo(FontStyles.Bold));
            Assert.That(_text.lineSpacing, Is.EqualTo(-5f));
            Assert.That(_text.characterSpacing, Is.EqualTo(2f));
        }

        [Test]
        public void Apply_AfterRoleStyleChanged_ReflectsNewStyle()
        {
            _table.SetRoleStyle(Style(LocalizedTextRole.Body, 24f, FontStyles.Normal, 0f, 0f));
            var binding = new LocalizedTextTypographyBinding { UseRole = true, Role = LocalizedTextRole.Body };
            binding.Apply(_text, DefaultFontSize, 0f, _text);

            _table.SetRoleStyle(Style(LocalizedTextRole.Body, 28f, FontStyles.Italic, 4f, -1f));
            binding.Apply(_text, DefaultFontSize, 0f, _text);

            Assert.That(_text.fontSize, Is.EqualTo(28f));
            Assert.That(_text.fontStyle, Is.EqualTo(FontStyles.Italic));
            Assert.That(_text.lineSpacing, Is.EqualTo(4f));
            Assert.That(_text.characterSpacing, Is.EqualTo(-1f));
        }

        [Test]
        public void Apply_WithoutRole_KeepsCurrentValues()
        {
            _table.SetRoleStyle(Style(LocalizedTextRole.Display, 60f, FontStyles.Bold, 10f, 10f));
            var binding = new LocalizedTextTypographyBinding { Role = LocalizedTextRole.Display };

            binding.Apply(_text, DefaultFontSize, 0f, _text);

            Assert.That(_text.fontSize, Is.EqualTo(DefaultFontSize));
            Assert.That(_text.lineSpacing, Is.EqualTo(InitialLineSpacing));
            Assert.That(_text.characterSpacing, Is.EqualTo(InitialCharacterSpacing));
        }

        [Test]
        public void Apply_WithRoleMissingFromTable_KeepsCurrentValues()
        {
            var binding = new LocalizedTextTypographyBinding { UseRole = true, Role = LocalizedTextRole.Badge };

            binding.Apply(_text, DefaultFontSize, 0f, _text);

            Assert.That(_text.fontSize, Is.EqualTo(DefaultFontSize));
            Assert.That(_text.lineSpacing, Is.EqualTo(InitialLineSpacing));
            Assert.That(_text.characterSpacing, Is.EqualTo(InitialCharacterSpacing));
        }

        [Test]
        public void Apply_WithRoleAndUsage_RoleWins()
        {
            _table.SetRoleStyle(Style(LocalizedTextRole.Caption, 14f, FontStyles.Normal, 0f, 0f));
            var binding = new LocalizedTextTypographyBinding
            {
                UseRole = true,
                Role = LocalizedTextRole.Caption,
                TextUsage = LocalizedTextUsage.Title,
            };

            binding.Apply(_text, DefaultFontSize, 0f, _text);

            Assert.That(_text.fontSize, Is.EqualTo(14f));
        }

        [Test]
        public void RoleValues_AreStableForSerialization()
        {
            Assert.That((int)LocalizedTextRole.Display, Is.EqualTo(0));
            Assert.That((int)LocalizedTextRole.Title, Is.EqualTo(1));
            Assert.That((int)LocalizedTextRole.Heading, Is.EqualTo(2));
            Assert.That((int)LocalizedTextRole.Body, Is.EqualTo(3));
            Assert.That((int)LocalizedTextRole.Button, Is.EqualTo(4));
            Assert.That((int)LocalizedTextRole.Caption, Is.EqualTo(5));
            Assert.That((int)LocalizedTextRole.Badge, Is.EqualTo(6));
        }

        private static LocalizedTextRoleStyle Style(
            LocalizedTextRole role, float size, FontStyles fontStyle, float lineSpacing, float characterSpacing)
        {
            return new LocalizedTextRoleStyle
            {
                Role = role,
                FontSize = size,
                FontStyle = fontStyle,
                LineSpacing = lineSpacing,
                CharacterSpacing = characterSpacing,
            };
        }

        private sealed class StubSource : ILocalizationSource
        {
            public StubSource(LocalizedTextStyleTable table)
            {
                StyleTable = table;
            }

            public LanguageNames CurrentLanguage => default;

            public FontRoleCatalog FontRoleCatalog => null;

            public LocalizedTextStyleTable StyleTable { get; }

            public bool TryGetString(string key, LanguageNames language, out string text)
            {
                text = null;
                return false;
            }

            public void AcquireFontLanguage(LanguageNames language)
            {
            }

            public void ReleaseFontLanguage(LanguageNames language)
            {
            }
        }
    }
}
