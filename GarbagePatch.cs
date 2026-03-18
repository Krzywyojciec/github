using HarmonyLib;

namespace DistrictDispatch
{
    [HarmonyPatch(typeof(GarbageTruckAI), "SetTarget")]
    public static class GarbagePatch
    {
        static bool Prefix(ushort vehicleID, ref Vehicle data, ref ushort targetBuilding)
        {
            if (targetBuilding == 0)
            {
                return true;
            }

            ushort sourceBuilding = data.m_sourceBuilding;
            if (sourceBuilding == 0)
            {
                return true;
            }

            return DispatchRestrictionHelper.ShouldAllowTarget(sourceBuilding, targetBuilding);
        }
    }
}