using ICities;
using UnityEngine;

namespace DistrictDispatch
{
    public class DistrictDispatchLoading : LoadingExtensionBase
    {
        private bool _isGameLoaded;

        public override void OnCreated(ILoading loading)
        {
            base.OnCreated(loading);
            Debug.Log(Localization.LoadingMessage);
        }

        public override void OnLevelLoaded(LoadMode mode)
        {
            base.OnLevelLoaded(mode);

            if (mode == LoadMode.NewGame ||
                mode == LoadMode.LoadGame ||
                mode == LoadMode.NewGameFromScenario)
            {
                _isGameLoaded = true;

                DistrictDispatchManager.SetMapLoaded(true);
                DistrictDispatchManager.InitializeFromMap();
                DistrictDispatchUI.Create();
                AreaSettingsWindow.Create();
                DistrictPanelUI.Create();
                DistrictInfoWindow.Create();

                Debug.Log(Localization.LevelLoadedMessage + " Mode: " + mode);
            }
        }

        public override void OnLevelUnloading()
        {
            if (_isGameLoaded)
            {
                AreaSettingsWindow.Destroy();
                DistrictSelectionWindow.Destroy();
                DistrictDispatchUI.Destroy();
                DistrictPanelUI.Destroy();
                DistrictInfoWindow.Destroy();

                DistrictDispatchManager.SetMapLoaded(false);
                DistrictDispatchManager.Reset();
                _isGameLoaded = false;
            }

            base.OnLevelUnloading();
            DistrictInfoWindow.Create();
        }
    }
}