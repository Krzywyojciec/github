using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class AreaSettingsWindow
    {
        private static UIPanel _panel;
        private static UIDragHandle _dragHandle;
        private static UILabel _titleLabel;
        private static UILabel _hintLabel;

        private static UIButton _globalButton;
        private static UIButton _localDistrictButton;
        private static UIButton _selectedDistrictsButton;
        private static UIButton _fallbackButton;
        private static UIButton _districtsButton;
        private static UIButton _closeButton;

        private static ushort _currentBuildingId;

        public static void Create()
        {
            if (_panel != null)
            {
                return;
            }

            UIView view = UIView.GetAView();
            if (view == null)
            {
                return;
            }

            _panel = view.AddUIComponent(typeof(UIPanel)) as UIPanel;
            if (_panel == null)
            {
                return;
            }

            _panel.name = "DistrictDispatchAreaSettingsWindow";
            _panel.width = 420f;
            _panel.height = 255f;
            _panel.isVisible = false;
            _panel.canFocus = true;
            _panel.isInteractive = true;
            _panel.backgroundSprite = "MenuPanel2";

            _dragHandle = _panel.AddUIComponent<UIDragHandle>();
            _dragHandle.width = _panel.width;
            _dragHandle.height = 32f;
            _dragHandle.relativePosition = new Vector3(0f, 0f);
            _dragHandle.target = _panel;

            _titleLabel = _dragHandle.AddUIComponent<UILabel>();
            _titleLabel.width = _panel.width - 60f;
            _titleLabel.height = 22f;
            _titleLabel.autoSize = false;
            _titleLabel.textScale = 0.95f;
            _titleLabel.relativePosition = new Vector3(12f, 7f);

            _closeButton = _dragHandle.AddUIComponent<UIButton>();
            _closeButton.text = "X";
            _closeButton.width = 28f;
            _closeButton.height = 22f;
            _closeButton.textScale = 0.8f;
            _closeButton.relativePosition = new Vector3(_panel.width - 36f, 5f);
            _closeButton.normalBgSprite = "ButtonMenu";
            _closeButton.hoveredBgSprite = "ButtonMenuHovered";
            _closeButton.pressedBgSprite = "ButtonMenuPressed";
            _closeButton.disabledBgSprite = "ButtonMenuDisabled";
            _closeButton.eventClicked += OnCloseClicked;

            _hintLabel = _panel.AddUIComponent<UILabel>();
            _hintLabel.width = _panel.width - 24f;
            _hintLabel.height = 32f;
            _hintLabel.autoSize = false;
            _hintLabel.wordWrap = true;
            _hintLabel.textScale = 0.78f;
            _hintLabel.relativePosition = new Vector3(12f, 38f);

            _globalButton = CreateOptionButton(12f, 82f);
            _globalButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
            {
                SetMode(DispatchMode.Global);
            };

            _localDistrictButton = CreateOptionButton(12f, 114f);
            _localDistrictButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
            {
                SetMode(DispatchMode.LocalDistrict);
            };

            _selectedDistrictsButton = CreateOptionButton(12f, 146f);
            _selectedDistrictsButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
            {
                SetMode(DispatchMode.SelectedDistricts);
            };

            _fallbackButton = CreateOptionButton(12f, 178f);
            _fallbackButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
            {
                ToggleFallback();
            };

            _districtsButton = _panel.AddUIComponent<UIButton>();
            _districtsButton.width = 160f;
            _districtsButton.height = 24f;
            _districtsButton.textScale = 0.8f;
            _districtsButton.relativePosition = new Vector3(12f, 214f);
            _districtsButton.normalBgSprite = "ButtonMenu";
            _districtsButton.hoveredBgSprite = "ButtonMenuHovered";
            _districtsButton.pressedBgSprite = "ButtonMenuPressed";
            _districtsButton.disabledBgSprite = "ButtonMenuDisabled";
            _districtsButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
            {
                if (_currentBuildingId != 0)
                {
                    DistrictSelectionWindow.Show(_currentBuildingId);
                }
            };
        }

        private static UIButton CreateOptionButton(float x, float y)
        {
            UIButton button = _panel.AddUIComponent<UIButton>();
            button.width = _panel.width - 24f;
            button.height = 24f;
            button.textScale = 0.8f;
            button.textHorizontalAlignment = UIHorizontalAlignment.Left;
            button.relativePosition = new Vector3(x, y);
            button.normalBgSprite = "ButtonMenu";
            button.hoveredBgSprite = "ButtonMenuHovered";
            button.pressedBgSprite = "ButtonMenuPressed";
            button.disabledBgSprite = "ButtonMenuDisabled";
            return button;
        }

        public static void Show(ushort buildingId)
        {
            Create();

            if (_panel == null)
            {
                return;
            }

            _currentBuildingId = buildingId;
            Refresh();
            CenterOnScreen();
            _panel.isVisible = true;
            _panel.BringToFront();
        }

        public static void Hide()
        {
            if (_panel != null)
            {
                _panel.isVisible = false;
            }

            _currentBuildingId = 0;
        }

        public static void Destroy()
        {
            if (_closeButton != null)
            {
                _closeButton.eventClicked -= OnCloseClicked;
            }

            if (_panel != null)
            {
                Object.Destroy(_panel.gameObject);
            }

            _panel = null;
            _dragHandle = null;
            _titleLabel = null;
            _hintLabel = null;
            _globalButton = null;
            _localDistrictButton = null;
            _selectedDistrictsButton = null;
            _fallbackButton = null;
            _districtsButton = null;
            _closeButton = null;
            _currentBuildingId = 0;
        }

        public static void Refresh()
        {
            if (_panel == null || _currentBuildingId == 0)
            {
                return;
            }

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(_currentBuildingId);

            _titleLabel.text = Localization.AreaSettingsTitle;
            _hintLabel.text = Localization.AreaSettingsHint;

            _globalButton.text = GetModePrefix(settings.Mode == DispatchMode.Global) + Localization.ModeGlobalText;
            _globalButton.tooltip = Localization.ModeGlobalTooltip;

            _localDistrictButton.text = GetModePrefix(settings.Mode == DispatchMode.LocalDistrict) + Localization.ModeLocalDistrictText;
            _localDistrictButton.tooltip = Localization.ModeLocalDistrictTooltip;

            _selectedDistrictsButton.text = GetModePrefix(settings.Mode == DispatchMode.SelectedDistricts) + Localization.ModeSelectedDistrictsText;
            _selectedDistrictsButton.tooltip = Localization.ModeSelectedDistrictsTooltip;

            _fallbackButton.text = GetTogglePrefix(settings.AllowOutsideFallback) + Localization.AllowOutsideFallbackText;
            _fallbackButton.tooltip = Localization.AllowOutsideFallbackTooltip;

            _districtsButton.text = Localization.SelectDistrictsButtonText;
            _districtsButton.tooltip = Localization.SelectDistrictsButtonTooltip;
            _districtsButton.isEnabled = settings.Mode == DispatchMode.SelectedDistricts;
        }

        private static string GetModePrefix(bool selected)
        {
            return selected ? "[x] " : "[ ] ";
        }

        private static string GetTogglePrefix(bool enabled)
        {
            return enabled ? "[x] " : "[ ] ";
        }

        private static void SetMode(DispatchMode mode)
        {
            if (_currentBuildingId == 0)
            {
                return;
            }

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(_currentBuildingId);
            settings.Mode = mode;

            Refresh();
            DistrictDispatchUI.Refresh();
        }

        private static void ToggleFallback()
        {
            if (_currentBuildingId == 0)
            {
                return;
            }

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(_currentBuildingId);
            settings.AllowOutsideFallback = !settings.AllowOutsideFallback;

            Refresh();
            DistrictDispatchUI.Refresh();
        }

        private static void CenterOnScreen()
        {
            UIView view = UIView.GetAView();
            if (view == null || _panel == null)
            {
                return;
            }

            _panel.relativePosition = new Vector3(
                (view.fixedWidth - _panel.width) * 0.5f,
                (view.fixedHeight - _panel.height) * 0.5f);
        }

        private static void OnCloseClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            Hide();
        }
    }
}