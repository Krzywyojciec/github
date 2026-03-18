using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class DistrictSelectionWindow
    {
        private static UIPanel _panel;
        private static UIDragHandle _dragHandle;
        private static UILabel _titleLabel;
        private static UILabel _hintLabel;
        private static UIButton _closeButton;
        private static UIScrollablePanel _listPanel;
        private static UIButton _applyButton;
        private static UIButton _cancelButton;
        private static UIButton _clearButton;
        private static UIButton _useBuildingDistrictButton;
        private static UILabel _emptyLabel;

        private static readonly List<UIButton> _districtButtons = new List<UIButton>();
        private static readonly HashSet<byte> _pendingDistricts = new HashSet<byte>();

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

            _panel.name = "DistrictDispatchSelectionWindow";
            _panel.width = 440f;
            _panel.height = 455f;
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
            _closeButton.eventClicked += OnCancelClicked;

            _hintLabel = _panel.AddUIComponent<UILabel>();
            _hintLabel.width = _panel.width - 24f;
            _hintLabel.height = 34f;
            _hintLabel.autoSize = false;
            _hintLabel.wordWrap = true;
            _hintLabel.textScale = 0.78f;
            _hintLabel.relativePosition = new Vector3(12f, 38f);

            _listPanel = _panel.AddUIComponent<UIScrollablePanel>();
            _listPanel.width = _panel.width - 24f;
            _listPanel.height = 295f;
            _listPanel.clipChildren = true;
            _listPanel.relativePosition = new Vector3(12f, 78f);

            _clearButton = _panel.AddUIComponent<UIButton>();
            _clearButton.width = 100f;
            _clearButton.height = 24f;
            _clearButton.textScale = 0.8f;
            _clearButton.relativePosition = new Vector3(12f, 386f);
            _clearButton.normalBgSprite = "ButtonMenu";
            _clearButton.hoveredBgSprite = "ButtonMenuHovered";
            _clearButton.pressedBgSprite = "ButtonMenuPressed";
            _clearButton.disabledBgSprite = "ButtonMenuDisabled";
            _clearButton.eventClicked += OnClearClicked;

            _useBuildingDistrictButton = _panel.AddUIComponent<UIButton>();
            _useBuildingDistrictButton.width = 165f;
            _useBuildingDistrictButton.height = 24f;
            _useBuildingDistrictButton.textScale = 0.78f;
            _useBuildingDistrictButton.relativePosition = new Vector3(122f, 386f);
            _useBuildingDistrictButton.normalBgSprite = "ButtonMenu";
            _useBuildingDistrictButton.hoveredBgSprite = "ButtonMenuHovered";
            _useBuildingDistrictButton.pressedBgSprite = "ButtonMenuPressed";
            _useBuildingDistrictButton.disabledBgSprite = "ButtonMenuDisabled";
            _useBuildingDistrictButton.eventClicked += OnUseBuildingDistrictClicked;

            _applyButton = _panel.AddUIComponent<UIButton>();
            _applyButton.width = 100f;
            _applyButton.height = 24f;
            _applyButton.textScale = 0.8f;
            _applyButton.relativePosition = new Vector3(328f, 386f);
            _applyButton.normalBgSprite = "ButtonMenu";
            _applyButton.hoveredBgSprite = "ButtonMenuHovered";
            _applyButton.pressedBgSprite = "ButtonMenuPressed";
            _applyButton.disabledBgSprite = "ButtonMenuDisabled";
            _applyButton.eventClicked += OnApplyClicked;

            _cancelButton = _panel.AddUIComponent<UIButton>();
            _cancelButton.width = 100f;
            _cancelButton.height = 24f;
            _cancelButton.textScale = 0.8f;
            _cancelButton.relativePosition = new Vector3(328f, 417f);
            _cancelButton.normalBgSprite = "ButtonMenu";
            _cancelButton.hoveredBgSprite = "ButtonMenuHovered";
            _cancelButton.pressedBgSprite = "ButtonMenuPressed";
            _cancelButton.disabledBgSprite = "ButtonMenuDisabled";
            _cancelButton.eventClicked += OnCancelClicked;
        }

        public static void Show(ushort buildingId)
        {
            Create();

            if (_panel == null)
            {
                return;
            }

            _currentBuildingId = buildingId;
            _pendingDistricts.Clear();

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(buildingId);

            foreach (byte districtId in settings.AllowedDistricts)
            {
                if (districtId != 0)
                {
                    _pendingDistricts.Add(districtId);
                }
            }

            RefreshTexts();
            RebuildDistrictList();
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
            _pendingDistricts.Clear();
        }

        public static void Destroy()
        {
            if (_closeButton != null)
            {
                _closeButton.eventClicked -= OnCancelClicked;
            }

            if (_clearButton != null)
            {
                _clearButton.eventClicked -= OnClearClicked;
            }

            if (_useBuildingDistrictButton != null)
            {
                _useBuildingDistrictButton.eventClicked -= OnUseBuildingDistrictClicked;
            }

            if (_applyButton != null)
            {
                _applyButton.eventClicked -= OnApplyClicked;
            }

            if (_cancelButton != null)
            {
                _cancelButton.eventClicked -= OnCancelClicked;
            }

            if (_panel != null)
            {
                Object.Destroy(_panel.gameObject);
            }

            _panel = null;
            _dragHandle = null;
            _titleLabel = null;
            _hintLabel = null;
            _closeButton = null;
            _listPanel = null;
            _applyButton = null;
            _cancelButton = null;
            _clearButton = null;
            _useBuildingDistrictButton = null;
            _emptyLabel = null;
            _districtButtons.Clear();
            _pendingDistricts.Clear();
            _currentBuildingId = 0;
        }

        private static void RefreshTexts()
        {
            string buildingName = DistrictDispatchManager.GetBuildingDisplayName(_currentBuildingId);

            _titleLabel.text = Localization.DistrictWindowTitle + " - " + buildingName;
            _hintLabel.text = Localization.DistrictWindowHint;
            _clearButton.text = Localization.ClearButtonText;
            _useBuildingDistrictButton.text = Localization.UseBuildingDistrictButtonText;
            _applyButton.text = Localization.ApplyButtonText;
            _cancelButton.text = Localization.CancelButtonText;
        }

        private static void RebuildDistrictList()
        {
            ClearDistrictRows();

            List<DistrictEntry> districts = DistrictDispatchManager.GetAllCreatedDistricts();

            if (districts.Count == 0)
            {
                _emptyLabel = _listPanel.AddUIComponent<UILabel>();
                _emptyLabel.width = _listPanel.width;
                _emptyLabel.height = 24f;
                _emptyLabel.autoSize = false;
                _emptyLabel.text = Localization.NoDistrictsDefinedText;
                _emptyLabel.textScale = 0.85f;
                _emptyLabel.relativePosition = new Vector3(0f, 0f);
                return;
            }

            float y = 0f;

            for (int i = 0; i < districts.Count; i++)
            {
                DistrictEntry entry = districts[i];
                byte districtId = entry.Id;
                string districtName = entry.Name;

                UIButton rowButton = _listPanel.AddUIComponent<UIButton>();
                rowButton.width = _listPanel.width - 6f;
                rowButton.height = 26f;
                rowButton.textScale = 0.8f;
                rowButton.textHorizontalAlignment = UIHorizontalAlignment.Left;
                rowButton.relativePosition = new Vector3(0f, y);
                rowButton.normalBgSprite = "ButtonMenu";
                rowButton.hoveredBgSprite = "ButtonMenuHovered";
                rowButton.pressedBgSprite = "ButtonMenuPressed";
                rowButton.disabledBgSprite = "ButtonMenuDisabled";
                rowButton.text = GetDistrictRowText(districtId, districtName);

                rowButton.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
                {
                    ToggleDistrict(districtId);
                };

                _districtButtons.Add(rowButton);
                y += 30f;
            }

            _listPanel.scrollPosition = Vector2.zero;
        }

        private static void ClearDistrictRows()
        {
            for (int i = 0; i < _districtButtons.Count; i++)
            {
                if (_districtButtons[i] != null)
                {
                    Object.Destroy(_districtButtons[i].gameObject);
                }
            }

            _districtButtons.Clear();

            if (_emptyLabel != null)
            {
                Object.Destroy(_emptyLabel.gameObject);
                _emptyLabel = null;
            }
        }

        private static string GetDistrictRowText(byte districtId, string districtName)
        {
            return (_pendingDistricts.Contains(districtId) ? "[x] " : "[ ] ") + districtName;
        }

        private static void RefreshDistrictRowTexts()
        {
            List<DistrictEntry> districts = DistrictDispatchManager.GetAllCreatedDistricts();
            int max = districts.Count < _districtButtons.Count ? districts.Count : _districtButtons.Count;

            for (int i = 0; i < max; i++)
            {
                _districtButtons[i].text = GetDistrictRowText(districts[i].Id, districts[i].Name);
            }
        }

        private static void ToggleDistrict(byte districtId)
        {
            if (_pendingDistricts.Contains(districtId))
            {
                _pendingDistricts.Remove(districtId);
            }
            else
            {
                _pendingDistricts.Add(districtId);
            }

            RefreshDistrictRowTexts();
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

        private static void OnClearClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            _pendingDistricts.Clear();
            RefreshDistrictRowTexts();
        }

        private static void OnUseBuildingDistrictClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            _pendingDistricts.Clear();

            byte buildingDistrictId = DistrictDispatchManager.GetBuildingDistrictId(_currentBuildingId);
            if (buildingDistrictId != 0)
            {
                _pendingDistricts.Add(buildingDistrictId);
            }

            RefreshDistrictRowTexts();
        }

        private static void OnApplyClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (_currentBuildingId == 0)
            {
                Hide();
                return;
            }

            DistrictDispatchManager.SetAllowedDistricts(_currentBuildingId, _pendingDistricts);
            DistrictDispatchUI.Refresh();
            AreaSettingsWindow.Refresh();
            Hide();
        }

        private static void OnCancelClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            Hide();
        }
    }
}