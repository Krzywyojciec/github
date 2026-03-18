using System.Collections.Generic;
using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class DistrictInfoWindow
    {
        private static UIPanel _panel;
        private static UIDragHandle _dragHandle;
        private static UILabel _title;
        private static UIButton _closeButton;
        private static UIScrollablePanel _content;

        private static byte _currentDistrict;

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

            _panel.name = "DistrictDispatchDistrictInfoWindow";
            _panel.width = 370f;
            _panel.height = 430f;
            _panel.backgroundSprite = "MenuPanel2";
            _panel.isVisible = false;
            _panel.canFocus = true;
            _panel.isInteractive = true;

            _dragHandle = _panel.AddUIComponent<UIDragHandle>();
            _dragHandle.width = _panel.width;
            _dragHandle.height = 30f;
            _dragHandle.relativePosition = new Vector3(0f, 0f);
            _dragHandle.target = _panel;

            _title = _dragHandle.AddUIComponent<UILabel>();
            _title.width = _panel.width - 50f;
            _title.height = 20f;
            _title.autoSize = false;
            _title.textScale = 0.95f;
            _title.relativePosition = new Vector3(12f, 6f);

            _closeButton = _dragHandle.AddUIComponent<UIButton>();
            _closeButton.text = "X";
            _closeButton.width = 26f;
            _closeButton.height = 20f;
            _closeButton.textScale = 0.8f;
            _closeButton.relativePosition = new Vector3(_panel.width - 34f, 5f);
            _closeButton.normalBgSprite = "ButtonMenu";
            _closeButton.hoveredBgSprite = "ButtonMenuHovered";
            _closeButton.pressedBgSprite = "ButtonMenuPressed";
            _closeButton.disabledBgSprite = "ButtonMenuDisabled";
            _closeButton.eventClicked += OnCloseClicked;

            _content = _panel.AddUIComponent<UIScrollablePanel>();
            _content.width = _panel.width - 20f;
            _content.height = _panel.height - 42f;
            _content.relativePosition = new Vector3(10f, 34f);
            _content.clipChildren = true;
            _content.autoLayout = false;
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
            _title = null;
            _closeButton = null;
            _content = null;
            _currentDistrict = 0;
        }

        public static void Show(byte districtId)
        {
            Create();

            if (_panel == null)
            {
                return;
            }

            _currentDistrict = districtId;
            _panel.isVisible = true;
            _panel.BringToFront();
            CenterOnScreen();
            Refresh();
        }

        public static void Hide()
        {
            if (_panel != null)
            {
                _panel.isVisible = false;
            }
        }

        public static void Refresh()
        {
            if (_panel == null || _content == null || _currentDistrict == 0)
            {
                return;
            }

            ClearContent();

            string districtName = DistrictDispatchManager.GetDistrictName(_currentDistrict);
            _title.text = Localization.GetDistrictDispatchTitle(districtName);

            Dictionary<string, List<ushort>> data = DistrictDispatchManager.GetBuildingsServingDistrict(_currentDistrict);

            float y = 0f;

            if (data.Count == 0)
            {
                UILabel empty = _content.AddUIComponent<UILabel>();
                empty.text = Localization.NoServicesAssignedText;
                empty.textScale = 0.82f;
                empty.relativePosition = new Vector3(0f, y);
                return;
            }

            string[] order = new string[] { "Garbage", "Police", "Fire", "HealthCare" };

            for (int i = 0; i < order.Length; i++)
            {
                string serviceKey = order[i];

                if (!data.ContainsKey(serviceKey))
                {
                    continue;
                }

                List<ushort> buildings = data[serviceKey];

                UILabel header = _content.AddUIComponent<UILabel>();
                header.text = Localization.GetServiceDisplayName(serviceKey);
                header.textScale = 0.86f;
                header.textColor = GetServiceColor(serviceKey);
                header.relativePosition = new Vector3(0f, y);
                y += 22f;

                for (int j = 0; j < buildings.Count; j++)
                {
                    ushort buildingId = buildings[j];

                    UIButton button = _content.AddUIComponent<UIButton>();
                    button.width = _content.width - 6f;
                    button.height = 22f;
                    button.textScale = 0.78f;
                    button.textHorizontalAlignment = UIHorizontalAlignment.Left;
                    button.text = "• " + DistrictDispatchManager.GetBuildingDisplayName(buildingId);
                    button.tooltip = Localization.GoToBuildingTooltip;
                    button.normalBgSprite = "SubcategoriesPanel";
                    button.hoveredBgSprite = "OptionsDropboxListboxHovered";
                    button.pressedBgSprite = "OptionsDropboxListboxHovered";
                    button.disabledBgSprite = "SubcategoriesPanel";
                    button.relativePosition = new Vector3(0f, y);

                    ushort capturedBuildingId = buildingId;
                    button.eventClicked += delegate (UIComponent c, UIMouseEventParameter p)
                    {
                        DistrictDispatchManager.FocusBuilding(capturedBuildingId);

                        if (_panel != null)
                        {
                            _panel.isVisible = true;
                            _panel.BringToFront();
                        }
                    };

                    y += 24f;
                }

                y += 10f;
            }
        }

        private static Color32 GetServiceColor(string serviceKey)
        {
            switch (serviceKey)
            {
                case "Garbage":
                    return new Color32(150, 110, 70, 255);      // brąz
                case "Police":
                    return new Color32(90, 150, 255, 255);      // niebieski
                case "Fire":
                    return new Color32(255, 95, 95, 255);       // czerwony
                case "HealthCare":
                    return new Color32(120, 220, 255, 255);     // jasnoniebieski
                default:
                    return new Color32(220, 220, 220, 255);
            }
        }

        private static void ClearContent()
        {
            if (_content == null)
            {
                return;
            }

            for (int i = _content.components.Count - 1; i >= 0; i--)
            {
                UIComponent component = _content.components[i];
                if (component != null)
                {
                    Object.Destroy(component.gameObject);
                }
            }
        }

        private static void CenterOnScreen()
        {
            UIView view = UIView.GetAView();
            if (view == null || _panel == null)
            {
                return;
            }

            _panel.relativePosition = new Vector3(
                (view.fixedWidth - _panel.width) * 0.5f + 220f,
                (view.fixedHeight - _panel.height) * 0.5f);
        }

        private static void OnCloseClicked(UIComponent component, UIMouseEventParameter eventParam)
        {
            Hide();
        }
    }
}