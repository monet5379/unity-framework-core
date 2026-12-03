using System;
using UnityEngine;

namespace Monet5379
{
    [CreateAssetMenu(fileName = "LocalizedTextStyleTable", menuName = "Monet5379/UI/Localized Text Style Table")]
    public class LocalizedTextStyleTable : ScriptableObject
    {
        [SerializeField]
        private LocalizedTextStyleEntry[] _entries = Array.Empty<LocalizedTextStyleEntry>();

        [SerializeField]
        private LocalizedTextRoleStyle[] _roleStyles = Array.Empty<LocalizedTextRoleStyle>();

        public bool TryGetStyle(LocalizedTextUsage usage, out LocalizedTextStyleEntry entry)
        {
            entry = default;
            if (usage == LocalizedTextUsage.None || _entries == null)
            {
                return false;
            }

            for (int i = 0; i < _entries.Length; i++)
            {
                if (_entries[i].Usage == usage)
                {
                    entry = _entries[i];
                    return true;
                }
            }

            return false;
        }

        public bool TryGetRoleStyle(LocalizedTextRole role, out LocalizedTextRoleStyle style)
        {
            style = default;
            if (_roleStyles == null)
            {
                return false;
            }

            for (int i = 0; i < _roleStyles.Length; i++)
            {
                if (_roleStyles[i].Role == role)
                {
                    style = _roleStyles[i];
                    return true;
                }
            }

            return false;
        }

        /// <summary>같은 역할 정의가 있으면 바꾸고, 없으면 추가한다. 적용된 텍스트는 다음 갱신 때 반영된다.</summary>
        public void SetRoleStyle(LocalizedTextRoleStyle style)
        {
            _roleStyles ??= Array.Empty<LocalizedTextRoleStyle>();
            for (int i = 0; i < _roleStyles.Length; i++)
            {
                if (_roleStyles[i].Role == style.Role)
                {
                    _roleStyles[i] = style;
                    return;
                }
            }

            Array.Resize(ref _roleStyles, _roleStyles.Length + 1);
            _roleStyles[^1] = style;
        }
    }
}
