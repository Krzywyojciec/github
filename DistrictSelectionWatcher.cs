using ICities;

namespace DistrictDispatch
{
    public class DistrictSelectionWatcher : ThreadingExtensionBase
    {
        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
        {
            if (!DistrictDispatchManager.IsMapLoaded)
            {
                return;
            }

            DistrictPanelUI.Refresh();
        }
    }
}