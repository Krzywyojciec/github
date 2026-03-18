using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class DistrictDispatchUI
    {
        private static CityServiceWorldInfoPanel _servicePanel;
        private static UIPanel _rootPanel;
        private static UIPanel _backgroundPanel;
        private static UILabel _titleLabel;
        private static UILabel _modeLabel;
        private static UIButton _modeButton;
        private static UILabel _districtsLabel;
        private static UIButton _districtsButton;

        private static bool _isCreated;
        private static ushort _lastSelectedBuildingId;

        public static void Create()
        {
            if (_isCreated)
            {
                return;
            }

            _servicePanel = UIView.library.Get<CityServiceWorldInfoPanel>(typeof(CityServiceWorldInfoPanel).Name);

            if (_servicePanel == null || _servicePanel.component == null)
            {
                Debug.Log("[District Dispatch] Could not find CityServiceWorldInfoPanel.");
                return;
            }

            _rootPanel = _servicePanel.component.AddUIComponent<UIPanel>();
            _rootPanel.name = "DistrictDispatchPanel";
            _rootPanel.width = _servicePanel.component.width - 20f;
            _rootPanel.height = 98f;
            _rootPanel.isVisible = false;

            _backgroundPanel = _rootPanel.AddUIComponent<UIPanel>();
            _backgroundPanel.name = "DistrictDispatchBuildingBackground";
            _backgroundPanel.width = _rootPanel.width;
            _backgroundPanel.height = _rootPanel.height;
            _backgroundPanel.backgroundSprite = "MenuPanel2";
            _backgroundPanel.opacity = 0.82f;
            _backgroundPanel.relativePosition = new Vector3(0f, 0f);

            _titleLabel = _rootPanel.AddUIComponent<UILabel>();
            _titleLabel.autoSize = false;
            _titleLabel.height = 18f;
            _titleLabel.textScale = 0.88f;
            _titleLabel.textAlignment = UIHorizontalAlignment.Center;
            _titleLabel.textColor = new Color32(230, 170, 90, 255);

            _modeLabel = _rootPanel.AddUIComponent<UILabel>();
            _modeLabel.autoSize = false;
            _modeLabel.height = 18f;
            _modeLabel.textScale = 0.80f;
            _modeLabel.textColor = new Color32(235, 235, 235, 255);

            _modeButton = _rootPanel.AddUIComponent<UIButton>();
            _modeButton.textScale = 0.76f;
            _modeButton.height = 20f;
            _modeButton.normalBgSprite = "ButtonMenu";
            _modeButton.hoveredBgSprite = "ButtonMenuHovered";
            _modeButton.pressedBgSprite = "ButtonMenuPressed";
            _modeButton.disabledBgSprite = "ButtonMenuDisabled";
            _modeButton.eventClicked += OnModeButtonClicked;

            _districtsLabel = _rootPanel.AddUIComponent<UILabel>();
            _districtsLabel.autoSize = false;
            _districtsLabel.height = 18f;
            _districtsLabel.textScale = 0.78f;
            _districtsLabel.textColor = new Color32(235, 235, 235, 255);

            _districtsButton = _rootPanel.AddUIComponent<UIButton>();
            _districtsButton.textScale = 0.76f;
            _districtsButton.height = 20f;
            _districtsButton.normalBgSprite = "ButtonMenu";
            _districtsButton.hoveredBgSprite = "ButtonMenuHovered";
            _districtsButton.pressedBgSprite = "ButtonMenuPressed";
            _districtsButton.disabledBgSprite = "ButtonMenuDisabled";
            _districtsButton.eventClicked += OnDistrictsButtonClicked;

            _isCreated = true;
        }

        public static void Destroy()
        {
            if (_modeButton != null)
            {
                _modeButton.eventClicked -= OnModeButtonClicked;
            }

            if (_districtsButton != null)
            {
                _districtsButton.eventClicked -= OnDistrictsButtonClicked;
            }

            if (_rootPanel != null)
            {
                Object.Destroy(_rootPanel.gameObject);
            }

            _servicePanel = null;
            _rootPanel = null;
            _backgroundPanel = null;
            _titleLabel = null;
            _modeLabel = null;
            _modeButton = null;
            _districtsLabel = null;
            _districtsButton = null;
            _lastSelectedBuildingId = 0;
            _isCreated = false;
        }

        public static void Refresh()
        {
            if (!_isCreated)
            {
                Create();
            }

            if (!_isCreated || _servicePanel == null || _servicePanel.component == null || _rootPanel == null)
            {
                return;
            }

            if (!_servicePanel.component.isVisible)
            {
                _lastSelectedBuildingId = 0;
                AreaSettingsWindow.Hide();
                DistrictSelectionWindow.Hide();
                _rootPanel.isVisible = false;
                return;
            }

            ushort selectedBuildingId = DistrictDispatchManager.GetSelectedSupportedBuildingId();

            if (selectedBuildingId != _lastSelectedBuildingId)
            {
                _lastSelectedBuildingId = selectedBuildingId;
            }

            if (selectedBuildingId == 0)
            {
                _rootPanel.isVisible = false;
                return;
            }

            UpdateLayout();

            _rootPanel.isVisible = true;

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(selectedBuildingId);

            _titleLabel.text = Localization.DispatchSectionTitle;
            _modeLabel.text = Localization.DispatchModeLabel;
            _modeButton.text = Localization.GetDispatchModeName(settings.Mode);
            _modeButton.tooltip = Localization.AreaSettingsHint;

            _districtsLabel.text = DistrictDispatchManager.GetDistrictSummaryText(selectedBuildingId);
            _districtsButton.text = Localization.SelectDistrictsButtonText;
            _districtsButton.tooltip = Localization.SelectDistrictsButtonTooltip;
            _districtsButton.isEnabled = settings.Mode == DispatchMode.SelectedDistricts;
        }

        private static void UpdateLayout()
        {
            float panelWidth = _servicePanel.component.width - 20f;
            _rootPanel.width = panelWidth;

            // było +6f, dajemy niżej żeby blok nie nachodził na panel budynku
            _rootPanel.relativePosition = new Vector3(10f, _servicePanel.component.height + 14f);

            if (_backgroundPanel != null)
            {
                _backgroundPanel.width = panelWidth;
                _backgroundPanel.height = _rootPanel.height;
            }

            float contentWidth = panelWidth;
            float titleWidth = 180f;
            float titleX = (contentWidth - titleWidth) * 0.5f;
            float labelWidth = contentWidth;
            float buttonWidth = 150f;
            float buttonX = (contentWidth - buttonWidth) * 0.5f;

            _titleLabel.width = titleWidth;
            _titleLabel.relativePosition = new Vector3(titleX, 4f);

            _modeLabel.width = labelWidth;
            _modeLabel.relativePosition = new Vector3(0f, 24f);

            _modeButton.width = buttonWidth;
            _modeButton.relativePosition = new Vector3(buttonX, 42f);

            _districtsLabel.width = labelWidth;
            _districtsLabel.relativePosition = new Vector3(0f, 64f);

            _districtsButton.width = buttonWidth;
            _districtsButton.relativePosition = new Vector3(buttonX, 78f);
        }

        private static void OnModeButtonClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            ushort buildingId = DistrictDispatchManager.GetSelectedSupportedBuildingId();
            if (buildingId != 0)
            {
                AreaSettingsWindow.Show(buildingId);
            }
        }

        private static void OnDistrictsButtonClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            ushort buildingId = DistrictDispatchManager.GetSelectedSupportedBuildingId();
            if (buildingId != 0)
            {
                DistrictSelectionWindow.Show(buildingId);
            }
        }
    }
}