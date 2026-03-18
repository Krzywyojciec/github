using System.Globalization;
using ColossalFramework;

namespace DistrictDispatch
{
    public static class Localization
    {
        private static readonly SavedInt LanguageSetting = new SavedInt("Language", "DistrictDispatch", 0, true);

        public static int LanguageSettingIndex
        {
            get { return LanguageSetting.value; }
        }

        public static string[] LanguageOptions
        {
            get
            {
                return new string[]
                {
                    "Auto",
                    "Polski",
                    "English"
                };
            }
        }

        public static void SetLanguage(int selectedIndex)
        {
            if (selectedIndex < 0 || selectedIndex > 2)
            {
                selectedIndex = 0;
            }

            LanguageSetting.value = selectedIndex;
        }

        private static int GetEffectiveLanguage()
        {
            if (LanguageSetting.value == 1)
            {
                return 1;
            }

            if (LanguageSetting.value == 2)
            {
                return 2;
            }

            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pl" ? 1 : 2;
        }

        public static bool IsPolish()
        {
            return GetEffectiveLanguage() == 1;
        }

        public static string ModName
        {
            get { return "District Dispatch"; }
        }

        public static string ModDescription
        {
            get
            {
                return IsPolish()
                    ? "Proste przypisywanie usług miejskich do dzielnic."
                    : "Simple assignment of city services to districts.";
            }
        }

        public static string SettingsLanguageLabel
        {
            get { return "Język / Language"; }
        }

        public static string LoadingMessage
        {
            get
            {
                return IsPolish()
                    ? "District Dispatch: mod został załadowany."
                    : "District Dispatch: mod has been loaded.";
            }
        }

        public static string LevelLoadedMessage
        {
            get
            {
                return IsPolish()
                    ? "District Dispatch: mapa została wczytana."
                    : "District Dispatch: level has been loaded.";
            }
        }

        public static string LevelUnloadingMessage
        {
            get
            {
                return IsPolish()
                    ? "District Dispatch: mapa jest zamykana."
                    : "District Dispatch: level is unloading.";
            }
        }

        public static string DispatchSectionTitle
        {
            get { return "District Dispatch"; }
        }

        public static string DispatchModeLabel
        {
            get
            {
                return IsPolish() ? "Obszar działania:" : "Dispatch area:";
            }
        }

        public static string SelectDistrictsButtonText
        {
            get
            {
                return IsPolish() ? "Wybierz dzielnice" : "Select districts";
            }
        }

        public static string SelectDistrictsButtonTooltip
        {
            get
            {
                return IsPolish()
                    ? "Otwórz okno wyboru dzielnic dla tego budynku."
                    : "Open the district selection window for this building.";
            }
        }

        public static string AreaSettingsTitle
        {
            get
            {
                return IsPolish() ? "Ustawienia obszaru działania" : "Dispatch area settings";
            }
        }

        public static string AreaSettingsHint
        {
            get
            {
                return IsPolish()
                    ? "Wybierz sposób działania budynku. Po najechaniu na opcję zobaczysz opis."
                    : "Choose how the building should operate. Hover an option to see its description.";
            }
        }

        public static string ModeGlobalText
        {
            get
            {
                return IsPolish() ? "Globalnie" : "Global";
            }
        }

        public static string ModeLocalDistrictText
        {
            get
            {
                return IsPolish() ? "Lokalna dzielnica" : "Local district";
            }
        }

        public static string ModeSelectedDistrictsText
        {
            get
            {
                return IsPolish() ? "Wybrane dzielnice" : "Selected districts";
            }
        }

        public static string ModeGlobalTooltip
        {
            get
            {
                return IsPolish()
                    ? "Obsługuj całe miasto."
                    : "Serve the entire city.";
            }
        }

        public static string ModeLocalDistrictTooltip
        {
            get
            {
                return IsPolish()
                    ? "Obsługuj tylko dzielnicę, w której stoi budynek."
                    : "Serve only the district where this building is located.";
            }
        }

        public static string ModeSelectedDistrictsTooltip
        {
            get
            {
                return IsPolish()
                    ? "Obsługuj tylko dzielnice wybrane ręcznie."
                    : "Serve only districts selected manually.";
            }
        }

        public static string AllowOutsideFallbackText
        {
            get
            {
                return IsPolish()
                    ? "Zezwalaj na wyjazd poza obszar"
                    : "Allow trips outside selected area";
            }
        }

        public static string AllowOutsideFallbackTooltip
        {
            get
            {
                return IsPolish()
                    ? "Po obsłużeniu wybranego obszaru budynek może obsługiwać też inne dzielnice."
                    : "After handling the selected area, the building may also serve other districts.";
            }
        }

        public static string ClearButtonText
        {
            get
            {
                return IsPolish() ? "Wyczyść" : "Clear";
            }
        }

        public static string CancelButtonText
        {
            get
            {
                return IsPolish() ? "Anuluj" : "Cancel";
            }
        }

        public static string ApplyButtonText
        {
            get
            {
                return IsPolish() ? "Zastosuj" : "Apply";
            }
        }

        public static string UseBuildingDistrictButtonText
        {
            get
            {
                return IsPolish() ? "Użyj dzielnicy budynku" : "Use building district";
            }
        }

        public static string DistrictWindowTitle
        {
            get
            {
                return IsPolish() ? "Wybór dzielnic" : "District selection";
            }
        }

        public static string DistrictWindowHint
        {
            get
            {
                return IsPolish()
                    ? "Wybierz dzielnice używane przez ten budynek."
                    : "Choose districts used by this building.";
            }
        }

        public static string NoDistrictsDefinedText
        {
            get
            {
                return IsPolish() ? "Brak utworzonych dzielnic." : "No districts have been created.";
            }
        }

        public static string DistrictsAllText
        {
            get
            {
                return IsPolish() ? "Dzielnice: wszystkie" : "Districts: all";
            }
        }

        public static string DistrictsAutomaticNoneText
        {
            get
            {
                return IsPolish()
                    ? "Dzielnice: automatycznie (brak dzielnicy)"
                    : "Districts: automatic (no district)";
            }
        }

        public static string GetDistrictsAutomaticText(string districtName)
        {
            return IsPolish()
                ? "Dzielnice: automatycznie (" + districtName + ")"
                : "Districts: automatic (" + districtName + ")";
        }

        public static string GetDistrictsSelectedText(string districtList)
        {
            return IsPolish()
                ? "Dzielnice: " + districtList
                : "Districts: " + districtList;
        }

        public static string GetUnnamedDistrictName(byte districtId)
        {
            return IsPolish() ? "Dzielnica " + districtId : "District " + districtId;
        }

        public static string GetDispatchModeName(DispatchMode mode)
        {
            switch (mode)
            {
                case DispatchMode.Global:
                    return ModeGlobalText;
                case DispatchMode.LocalDistrict:
                    return ModeLocalDistrictText;
                case DispatchMode.SelectedDistricts:
                    return ModeSelectedDistrictsText;
                default:
                    return IsPolish() ? "Nieznany" : "Unknown";
            }
        }

        public static string GetModeChangedMessage(string buildingName, DispatchMode mode)
        {
            return IsPolish()
                ? string.Format("District Dispatch: budynek '{0}' ma teraz tryb: {1}.", buildingName, GetDispatchModeName(mode))
                : string.Format("District Dispatch: building '{0}' is now set to mode: {1}.", buildingName, GetDispatchModeName(mode));
        }

        public static string GetDistrictSelectionSavedMessage(string buildingName)
        {
            return IsPolish()
                ? string.Format("District Dispatch: zapisano wybór dzielnic dla budynku '{0}'.", buildingName)
                : string.Format("District Dispatch: district selection saved for building '{0}'.", buildingName);
        }
        public static string ShowDetailsButtonText
        {
            get
            {
                return IsPolish() ? "Pokaż szczegóły" : "Show details";
            }
        }

        public static string ShowDetailsButtonTooltip
        {
            get
            {
                return IsPolish()
                    ? "Pokaż listę budynków obsługujących tę dzielnicę."
                    : "Show the list of buildings serving this district.";
            }
        }

        public static string NoServicesAssignedText
        {
            get
            {
                return IsPolish()
                    ? "Brak przypisanych służb."
                    : "No assigned services.";
            }
        }

        public static string GoToBuildingTooltip
        {
            get
            {
                return IsPolish()
                    ? "Kliknij, aby przejść do tego budynku."
                    : "Click to go to this building.";
            }
        }

        public static string GetDistrictDispatchTitle(string districtName)
        {
            return "District Dispatch - " + districtName;
        }

        public static string GetServiceDisplayName(string serviceKey)
        {
            if (IsPolish())
            {
                switch (serviceKey)
                {
                    case "Garbage":
                        return "■ Śmieci";
                    case "Police":
                        return "★ Policja";
                    case "Fire":
                        return "▲ Straż";
                    case "HealthCare":
                        return "✚ Zdrowie";
                    default:
                        return serviceKey;
                }
            }

            switch (serviceKey)
            {
                case "Garbage":
                    return "■ Garbage";
                case "Police":
                    return "★ Police";
                case "Fire":
                    return "▲ Fire";
                case "HealthCare":
                    return "✚ HealthCare";
                default:
                    return serviceKey;
            }
        }

        public static string GetDistrictSummaryCountsText(int garbage, int police, int fire, int health)
        {
            if (IsPolish())
            {
                return "Śmieci: " + garbage +
                       "   Policja: " + police +
                       "\nStraż: " + fire +
                       "   Zdrowie: " + health;
            }

            return "Garbage: " + garbage +
                   "   Police: " + police +
                   "\nFire: " + fire +
                   "   HealthCare: " + health;
        }
    }
}