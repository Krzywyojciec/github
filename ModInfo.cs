using ICities;

namespace DistrictDispatch
{
    public class ModInfo : IUserMod
    {
        public string Name
        {
            get { return Localization.ModName; }
        }

        public string Description
        {
            get { return Localization.ModDescription; }
        }

        public void OnSettingsUI(UIHelperBase helper)
        {
            helper.AddDropdown(
                Localization.SettingsLanguageLabel,
                Localization.LanguageOptions,
                Localization.LanguageSettingIndex,
                OnLanguageChanged);
        }

        private void OnLanguageChanged(int selectedIndex)
        {
            Localization.SetLanguage(selectedIndex);
        }
    }
}