using ColossalFramework;
using ICities;

namespace DistrictDispatch
{
    public class DistrictDispatchThreading : ThreadingExtensionBase
    {
        private uint _lastBuildingScanFrame;
        private uint _lastUiRefreshFrame;

        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
        {
            base.OnUpdate(realTimeDelta, simulationTimeDelta);

            if (!DistrictDispatchManager.IsMapLoaded)
            {
                return;
            }

            uint currentFrame = Singleton<SimulationManager>.instance.m_currentFrameIndex;

            if (currentFrame - _lastUiRefreshFrame >= 16)
            {
                _lastUiRefreshFrame = currentFrame;
                DistrictDispatchUI.Refresh();
            }

            if (currentFrame - _lastBuildingScanFrame >= 256)
            {
                _lastBuildingScanFrame = currentFrame;
                DistrictDispatchManager.ScanForBuildingChanges();
            }
        }
    }
}