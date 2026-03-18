using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class DistrictPanelUI
    {
        private static DistrictWorldInfoPanel _districtPanel;
        private static UIPanel _rootPanel;
        private static UIPanel _backgroundPanel;
        private static UILabel _titleLabel;
        private static UILabel _summaryLabel;
        private static UIButton _detailsButton;

        private static bool _isCreated;
        private static byte _lastDistrictId;

        public static void Create()
        {
            if (_isCreated)
            {
                return;
            }

            _districtPanel = UIView.library.Get<DistrictWorldInfoPanel>(typeof(DistrictWorldInfoPanel).Name);

            if (_districtPanel == null || _districtPanel.component == null)
            {
                Debug.Log("[District Dispatch] Could not find DistrictWorldInfoPanel.");
                return;
            }

            _rootPanel = _districtPanel.component.AddUIComponent<UIPanel>();
            _rootPanel.name = "DistrictDispatchDistrictPanel";
            _rootPanel.width = _districtPanel.component.width - 16f;
            _rootPanel.height = 82f;
            _rootPanel.isVisible = false;

            _backgroundPanel = _rootPanel.AddUIComponent<UIPanel>();
            _backgroundPanel.name = "DistrictDispatchDistrictBackground";
            _backgroundPanel.width = _rootPanel.width;
            _backgroundPanel.height = _rootPanel.height;
            _backgroundPanel.backgroundSprite = "MenuPanel2";
            _backgroundPanel.opacity = 0.82f;
            _backgroundPanel.relativePosition = new Vector3(0f, 0f);

            _titleLabel = _rootPanel.AddUIComponent<UILabel>();
            _titleLabel.autoSize = false;
            _titleLabel.height = 18f;
            _titleLabel.textScale = 0.88f;
            _titleLabel.textColor = new Color32(230, 170, 90, 255);

            _summaryLabel = _rootPanel.AddUIComponent<UILabel>();
            _summaryLabel.autoSize = false;
            _summaryLabel.height = 36f;
            _summaryLabel.wordWrap = true;
            _summaryLabel.textScale = 0.76f;
            _summaryLabel.textColor = new Color32(235, 235, 235, 255);

            _detailsButton = _rootPanel.AddUIComponent<UIButton>();
            _detailsButton.width = 122f;
            _detailsButton.height = 20f;
            _detailsButton.textScale = 0.74f;
            _detailsButton.normalBgSprite = "ButtonMenu";
            _detailsButton.hoveredBgSprite = "ButtonMenuHovered";
            _detailsButton.pressedBgSprite = "ButtonMenuPressed";
            _detailsButton.disabledBgSprite = "ButtonMenuDisabled";
            _detailsButton.eventClicked += OnDetailsClicked;

            _isCreated = true;
        }

        public static void Destroy()
        {
            if (_detailsButton != null)
            {
                _detailsButton.eventClicked -= OnDetailsClicked;
            }

            if (_rootPanel != null)
            {
                Object.Destroy(_rootPanel.gameObject);
            }

            _districtPanel = null;
            _rootPanel = null;
            _backgroundPanel = null;
            _titleLabel = null;
            _summaryLabel = null;
            _detailsButton = null;
            _lastDistrictId = 0;
            _isCreated = false;
        }

        public static void Refresh()
        {
            if (!_isCreated)
            {
                Create();
            }

            if (!_isCreated || _districtPanel == null || _districtPanel.component == null || _rootPanel == null)
            {
                return;
            }

            if (!_districtPanel.component.isVisible)
            {
                _lastDistrictId = 0;
                _rootPanel.isVisible = false;
                return;
            }

            InstanceID instanceId = WorldInfoPanel.GetCurrentInstanceID();

            if (instanceId.Type != InstanceType.District || instanceId.District == 0)
            {
                _lastDistrictId = 0;
                _rootPanel.isVisible = false;
                return;
            }

            byte districtId = instanceId.District;
            _lastDistrictId = districtId;

            UpdateLayout();

            _rootPanel.isVisible = true;
            _titleLabel.text = Localization.DispatchSectionTitle;
            _summaryLabel.text = BuildSummaryText(districtId);
            _detailsButton.text = Localization.ShowDetailsButtonText;
            _detailsButton.tooltip = Localization.ShowDetailsButtonTooltip;
        }

        private static string BuildSummaryText(byte districtId)
        {
            Dictionary<string, List<ushort>> data = DistrictDispatchManager.GetBuildingsServingDistrict(districtId);

            int garbage = data.ContainsKey("Garbage") ? data["Garbage"].Count : 0;
            int police = data.ContainsKey("Police") ? data["Police"].Count : 0;
            int fire = data.ContainsKey("Fire") ? data["Fire"].Count : 0;
            int health = data.ContainsKey("HealthCare") ? data["HealthCare"].Count : 0;

            return Localization.GetDistrictSummaryCountsText(garbage, police, fire, health);
        }

        private static void UpdateLayout()
        {
            float panelWidth = _districtPanel.component.width - 16f;
            _rootPanel.width = panelWidth;
            _rootPanel.relativePosition = new Vector3(8f, _districtPanel.component.height + 6f);

            if (_backgroundPanel != null)
            {
                _backgroundPanel.width = panelWidth;
                _backgroundPanel.height = _rootPanel.height;
            }

            _titleLabel.width = panelWidth - 12f;
            _titleLabel.relativePosition = new Vector3(6f, 4f);

            _summaryLabel.width = panelWidth - 140f;
            _summaryLabel.relativePosition = new Vector3(6f, 24f);

            _detailsButton.relativePosition = new Vector3(panelWidth - _detailsButton.width - 6f, 50f);
        }

        private static void OnDetailsClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            if (_lastDistrictId != 0)
            {
                DistrictInfoWindow.Show(_lastDistrictId);
            }
        }
    }
}