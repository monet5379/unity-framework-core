using System;
using TMPro;

namespace Monet5379
{
    /// <summary>역할 하나의 타이포그래피 정의. 크기 0 이하는 기본 크기를 유지한다.</summary>
    [Serializable]
    public struct LocalizedTextRoleStyle
    {
        public LocalizedTextRole Role;
        public float FontSize;
        public FontStyles FontStyle;
        public float LineSpacing;
        public float CharacterSpacing;
    }
}
