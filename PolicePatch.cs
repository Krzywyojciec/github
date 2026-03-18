using HarmonyLib;

namespace DistrictDispatch
{
    [HarmonyPatch(typeof(PoliceCarAI), "SetTarget")]
    public static class PolicePatch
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