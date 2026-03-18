using System.Collections.Generic;

namespace DistrictDispatch
{
    public class ServiceBuildingSettings
    {
        public ushort BuildingId;
        public DispatchMode Mode;
        public bool AllowOutsideFallback;
        public HashSet<byte> AllowedDistricts;

        public ServiceBuildingSettings(ushort buildingId)
        {
            BuildingId = buildingId;
            Mode = DispatchMode.Global;
            AllowOutsideFallback = false;
            AllowedDistricts = new HashSet<byte>();
        }

        public bool HasDistrictRestriction()
        {
            return Mode == DispatchMode.SelectedDistricts;
        }
    }
}