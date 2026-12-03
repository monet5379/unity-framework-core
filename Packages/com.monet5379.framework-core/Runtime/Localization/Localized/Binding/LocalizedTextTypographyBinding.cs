using ConditionalLog;
using TMPro;
using UnityEngine;

namespace Monet5379
{
    [System.Serializable]
    public class LocalizedTextTypographyBinding
    {
        public int CustomAdditionalFontSize;

        /// <summary>켜면 <see cref="Role"/> 정의를 적용한다. 끄면 줄 간격·자간을 건드리지 않는다.</summary>
        public bool UseRole;

        public LocalizedTextRole Role;

        public void Apply(TextMeshProUGUI text, float defaultFontSize, float customFontSizeOverride, Component owner)
        {
            if (text == null)
            {
                return;
            }

            FontStyles fontStyle = FontStyles.Normal;
            float fontSize = defaultFontSize;

            ILocalizationSource source = LocalizationContext.Source;
            LocalizedTextStyleTable table = source?.StyleTable;
            if (UseRole
                && table != null
                && table.TryGetRoleStyle(Role, out LocalizedTextRoleStyle roleStyle))
            {
                fontStyle = roleStyle.FontStyle;
                if (roleStyle.FontSize > 0f)
                {
                    fontSize = roleStyle.FontSize;
                }

                text.lineSpacing = roleStyle.LineSpacing;
                text.characterSpacing = roleStyle.CharacterSpacing;
            }

            if (customFontSizeOverride > 0f)
            {
                fontSize = customFontSizeOverride;
            }
            else if (fontSize > 0f)
            {
                fontSize += CustomAdditionalFontSize;
            }

            text.fontStyle = fontStyle;

            if (fontSize > 0f && text.fontSize != fontSize)
            {
                text.enableAutoSizing = false;
                text.fontSize = fontSize;

                GameLog.Info(
                    LocalizationLogTags.Font,
                    "LocalizedText 스타일 적용: {0}, size={1}, {2}",
                    UseRole ? "role=" + Role : "role=off",
                    text.fontSize,
                    owner.GetHierarchyPath());
            }
        }
    }
}
