using ColossalFramework;

namespace DistrictDispatch
{
    public static class DispatchRestrictionHelper
    {
        public static bool ShouldAllowTarget(ushort sourceBuilding, ushort targetBuilding)
        {
            if (sourceBuilding == 0 || targetBuilding == 0)
            {
                return true;
            }

            ServiceBuildingSettings settings = DistrictDispatchManager.GetOrCreateSettings(sourceBuilding);

            if (settings.Mode == DispatchMode.Global)
            {
                return true;
            }

            Building targetBuildingData = Singleton<BuildingManager>.instance.m_buildings.m_buffer[targetBuilding];
            byte district = Singleton<DistrictManager>.instance.GetDistrict(targetBuildingData.m_position);

            bool allowed = DistrictDispatchManager.IsDistrictAllowed(sourceBuilding, district);

            if (allowed)
            {
                return true;
            }

            return settings.AllowOutsideFallback;
        }
    }
}