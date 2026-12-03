using TMPro;

namespace Monet5379
{
    public partial class UILocalizedText
    {
        public override void AutoGetComponents()
        {
            base.AutoGetComponents();
            EnsureTextMeshProAssigned();
        }

        private void EnsureTextMeshProAssigned()
        {
            if (_textMeshPro == null)
            {
                _textMeshPro = GetComponent<TextMeshProUGUI>();
            }
        }

        private void EnsureRaycastTargetDisabled()
        {
            if (_textMeshPro != null && _textMeshPro.raycastTarget)
            {
                _textMeshPro.raycastTarget = false;
            }
        }

        private void OnValidate()
        {
            Font.ValidateEnumStrings(this.GetHierarchyPath());
        }

        public override void AutoSetting()
        {
            base.AutoSetting();

            EnsureTextMeshProAssigned();
            EnsureRaycastTargetDisabled();

            Content.AutoSettingStringKey();
            Font.AutoSetting();
        }
    }
}
