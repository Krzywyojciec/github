using System.Collections.Generic;
using ColossalFramework;
using ColossalFramework.UI;
using UnityEngine;

namespace DistrictDispatch
{
    public static class DistrictDispatchManager
    {
        private static readonly Dictionary<ushort, ServiceBuildingSettings> _buildingSettings =
            new Dictionary<ushort, ServiceBuildingSettings>();

        private static bool _isMapLoaded;

        public static bool IsMapLoaded
        {
            get { return _isMapLoaded; }
        }

        public static int Count
        {
            get { return _buildingSettings.Count; }
        }

        public static void SetMapLoaded(bool value)
        {
            _isMapLoaded = value;
        }

        public static void Reset()
        {
            _buildingSettings.Clear();
        }
        public static void FocusBuilding(ushort buildingId)
        {
            if (buildingId == 0)
            {
                return;
            }

            Building building = Singleton<BuildingManager>.instance.m_buildings.m_buffer[buildingId];
            Vector3 position = building.m_position;

            InstanceID instanceId = default(InstanceID);
            instanceId.Building = buildingId;

            ToolsModifierControl.cameraController.SetTarget(instanceId, position, true);
            WorldInfoPanel.Show<CityServiceWorldInfoPanel>(position, instanceId);
        }

        public static void InitializeFromMap()
        {
            Reset();

            if (!_isMapLoaded)
            {
                return;
            }

            BuildingManager buildingManager = Singleton<BuildingManager>.instance;
            int registeredCount = 0;

            for (ushort i = 0; i < buildingManager.m_buildings.m_size; i++)
            {
                if (!CanRegisterBuilding(i))
                {
                    continue;
                }

                _buildingSettings.Add(i, new ServiceBuildingSettings(i));
                registeredCount++;
            }

            Debug.Log("[District Dispatch] Registered service buildings on load: " + registeredCount);
        }

        public static void ScanForBuildingChanges()
        {
            if (!_isMapLoaded)
            {
                return;
            }

            BuildingManager buildingManager = Singleton<BuildingManager>.instance;
            int addedCount = 0;
            int removedCount = 0;

            for (ushort i = 0; i < buildingManager.m_buildings.m_size; i++)
            {
                if (_buildingSettings.ContainsKey(i))
                {
                    continue;
                }

                if (!CanRegisterBuilding(i))
                {
                    continue;
                }

                _buildingSettings.Add(i, new ServiceBuildingSettings(i));
                addedCount++;
            }

            List<ushort> toRemove = null;

            foreach (KeyValuePair<ushort, ServiceBuildingSettings> pair in _buildingSettings)
            {
                if (IsStillValidRegisteredBuilding(pair.Key))
                {
                    continue;
                }

                if (toRemove == null)
                {
                    toRemove = new List<ushort>();
                }

                toRemove.Add(pair.Key);
            }

            if (toRemove != null)
            {
                for (int i = 0; i < toRemove.Count; i++)
                {
                    _buildingSettings.Remove(toRemove[i]);
                    removedCount++;
                }
            }

            if (addedCount > 0 || removedCount > 0)
            {
                Debug.Log("[District Dispatch] Building scan result | Added: " + addedCount +
                          " Removed: " + removedCount +
                          " Total: " + _buildingSettings.Count);
            }
        }

        public static ServiceBuildingSettings GetOrCreateSettings(ushort buildingId)
        {
            ServiceBuildingSettings settings;

            if (_buildingSettings.TryGetValue(buildingId, out settings))
            {
                return settings;
            }

            settings = new ServiceBuildingSettings(buildingId);
            _buildingSettings[buildingId] = settings;
            return settings;
        }

        public static void SetAllowedDistricts(ushort buildingId, IEnumerable<byte> districtIds)
        {
            ServiceBuildingSettings settings = GetOrCreateSettings(buildingId);
            settings.AllowedDistricts.Clear();

            if (districtIds == null)
            {
                return;
            }

            foreach (byte districtId in districtIds)
            {
                if (districtId != 0)
                {
                    settings.AllowedDistricts.Add(districtId);
                }
            }
        }

        public static ushort GetSelectedSupportedBuildingId()
        {
            InstanceID instanceId = WorldInfoPanel.GetCurrentInstanceID();

            if (instanceId.Type != InstanceType.Building)
            {
                return 0;
            }

            if (instanceId.Building == 0)
            {
                return 0;
            }

            if (!IsSupportedBuilding(instanceId.Building))
            {
                return 0;
            }

            return instanceId.Building;
        }

        public static bool IsSupportedBuilding(ushort buildingId)
        {
            return CanRegisterBuilding(buildingId);
        }

        public static string GetBuildingDisplayName(ushort buildingId)
        {
            if (buildingId == 0)
            {
                return "Building #0";
            }

            InstanceID instanceId = default(InstanceID);
            instanceId.Building = buildingId;

            string displayName = Singleton<BuildingManager>.instance.GetBuildingName(buildingId, instanceId);
            if (!string.IsNullOrEmpty(displayName))
            {
                return displayName;
            }

            Building building = Singleton<BuildingManager>.instance.m_buildings.m_buffer[buildingId];
            BuildingInfo info = building.Info;

            if (info == null)
            {
                return "Building #" + buildingId;
            }

            if (!string.IsNullOrEmpty(info.name))
            {
                return info.name;
            }

            return "Building #" + buildingId;
        }

        public static byte GetBuildingDistrictId(ushort buildingId)
        {
            if (buildingId == 0)
            {
                return 0;
            }

            Building building = Singleton<BuildingManager>.instance.m_buildings.m_buffer[buildingId];

            if ((building.m_flags & Building.Flags.Created) == 0)
            {
                return 0;
            }

            return Singleton<DistrictManager>.instance.GetDistrict(building.m_position);
        }

        public static string GetDistrictName(byte districtId)
        {
            if (districtId == 0)
            {
                return string.Empty;
            }

            string name = Singleton<DistrictManager>.instance.GetDistrictName(districtId);

            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            return Localization.GetUnnamedDistrictName(districtId);
        }

        public static List<DistrictEntry> GetAllCreatedDistricts()
        {
            DistrictManager districtManager = Singleton<DistrictManager>.instance;
            List<DistrictEntry> result = new List<DistrictEntry>();

            for (int i = 1; i < districtManager.m_districts.m_size && i < 256; i++)
            {
                District district = districtManager.m_districts.m_buffer[i];

                if ((district.m_flags & District.Flags.Created) == 0)
                {
                    continue;
                }

                byte districtId = (byte)i;
                result.Add(new DistrictEntry(districtId, GetDistrictName(districtId)));
            }

            result.Sort(delegate (DistrictEntry a, DistrictEntry b)
            {
                return string.Compare(a.Name, b.Name, true);
            });

            return result;
        }

        public static string GetDistrictSummaryText(ushort buildingId)
        {
            ServiceBuildingSettings settings = GetOrCreateSettings(buildingId);

            if (settings.Mode == DispatchMode.Global)
            {
                return Localization.DistrictsAllText;
            }

            if (settings.Mode == DispatchMode.LocalDistrict)
            {
                byte buildingDistrictId = GetBuildingDistrictId(buildingId);

                if (buildingDistrictId == 0)
                {
                    return Localization.DistrictsAutomaticNoneText;
                }

                return Localization.GetDistrictsAutomaticText(GetDistrictName(buildingDistrictId));
            }

            List<string> districtNames = new List<string>();

            foreach (byte districtId in settings.AllowedDistricts)
            {
                if (districtId != 0)
                {
                    districtNames.Add(GetDistrictName(districtId));
                }
            }

            districtNames.Sort(delegate (string a, string b)
            {
                return string.Compare(a, b, true);
            });

            if (districtNames.Count == 0)
            {
                return Localization.DistrictsAutomaticNoneText;
            }

            if (districtNames.Count <= 2)
            {
                return Localization.GetDistrictsSelectedText(string.Join(", ", districtNames.ToArray()));
            }

            string preview = districtNames[0] + ", " + districtNames[1] + " +" + (districtNames.Count - 2);
            return Localization.GetDistrictsSelectedText(preview);
        }

        public static bool IsDistrictAllowed(ushort buildingId, byte district)
        {
            ServiceBuildingSettings settings = GetOrCreateSettings(buildingId);

            if (settings.Mode == DispatchMode.Global)
            {
                return true;
            }

            if (district == 0)
            {
                return false;
            }

            if (settings.Mode == DispatchMode.LocalDistrict)
            {
                byte buildingDistrict = GetBuildingDistrictId(buildingId);
                return buildingDistrict != 0 && buildingDistrict == district;
            }

            if (settings.AllowedDistricts != null && settings.AllowedDistricts.Count > 0)
            {
                return settings.AllowedDistricts.Contains(district);
            }

            return false;
        }

        private static bool CanRegisterBuilding(ushort buildingId)
        {
            Building building = Singleton<BuildingManager>.instance.m_buildings.m_buffer[buildingId];

            if ((building.m_flags & Building.Flags.Created) == 0)
            {
                return false;
            }

            BuildingInfo info = building.Info;

            if (info == null)
            {
                return false;
            }

            return IsSupportedServiceBuilding(info);
        }

        private static bool IsStillValidRegisteredBuilding(ushort buildingId)
        {
            if (buildingId == 0)
            {
                return false;
            }

            return CanRegisterBuilding(buildingId);
        }

        private static bool IsSupportedServiceBuilding(BuildingInfo info)
        {
            ItemClass.Service service = info.GetService();

            if (service == ItemClass.Service.Garbage)
            {
                return true;
            }

            if (service == ItemClass.Service.PoliceDepartment)
            {
                return true;
            }

            if (service == ItemClass.Service.FireDepartment)
            {
                return true;
            }

            if (service == ItemClass.Service.HealthCare)
            {
                return true;
            }

            return false;
        }
        public static string GetServiceKey(ushort buildingId)
        {
            Building building = Singleton<BuildingManager>.instance.m_buildings.m_buffer[buildingId];
            BuildingInfo info = building.Info;

            if (info == null)
            {
                return "Unknown";
            }

            ItemClass.Service service = info.GetService();

            switch (service)
            {
                case ItemClass.Service.Garbage:
                    return "Garbage";

                case ItemClass.Service.PoliceDepartment:
                    return "Police";

                case ItemClass.Service.FireDepartment:
                    return "Fire";

                case ItemClass.Service.HealthCare:
                    return "HealthCare";

                default:
                    return "Unknown";
            }
        }
            public static Dictionary<string, List<ushort>> GetBuildingsServingDistrict(byte districtId)
        {
            Dictionary<string, List<ushort>> result = new Dictionary<string, List<ushort>>();

            foreach (var pair in _buildingSettings)
            {
                ushort buildingId = pair.Key;
                ServiceBuildingSettings settings = pair.Value;

                if (!IsBuildingServingDistrict(buildingId, districtId))
                {
                    continue;
                }

                string service = GetServiceKey(buildingId);

                if (!result.ContainsKey(service))
                {
                    result[service] = new List<ushort>();
                }

                result[service].Add(buildingId);
            }

            return result;
        }

        private static bool IsBuildingServingDistrict(ushort buildingId, byte districtId)
        {
            ServiceBuildingSettings settings = GetOrCreateSettings(buildingId);

            if (settings.Mode == DispatchMode.Global)
            {
                return true;
            }

            if (settings.Mode == DispatchMode.LocalDistrict)
            {
                return GetBuildingDistrictId(buildingId) == districtId;
            }

            if (settings.Mode == DispatchMode.SelectedDistricts)
            {
                return settings.AllowedDistricts.Contains(districtId);
            }

            return false;
        }
    }
    }