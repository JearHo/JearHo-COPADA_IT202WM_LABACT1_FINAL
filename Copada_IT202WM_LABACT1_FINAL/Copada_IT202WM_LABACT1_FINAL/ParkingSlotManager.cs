using System;
using System.Collections.Generic;

namespace SmartParkingSystem
{
    public class ParkingSlotManager
    {
        public int TotalSlots { get; private set; }

        private bool[]                          _occupied;
        private Dictionary<int, ParkingVehicle> _vehicles;

        public ParkingSlotManager(int totalSlots = 20)
        {
            TotalSlots = totalSlots;
            _occupied  = new bool[totalSlots + 1];
            _vehicles  = new Dictionary<int, ParkingVehicle>();
        }

        public bool IsOccupied(int slot)  { return _occupied[slot]; }
        public bool IsAvailable(int slot) { return !_occupied[slot]; }

        public int AvailableCount()
        {
            int count = 0;
            for (int i = 1; i <= TotalSlots; i++)
                if (!_occupied[i]) count++;
            return count;
        }

        public int OccupiedCount() { return TotalSlots - AvailableCount(); }

        public ParkingVehicle GetVehicle(int slot)
        {
            if (_vehicles.ContainsKey(slot)) return _vehicles[slot];
            return null;
        }

        public IEnumerable<ParkingVehicle> GetAllVehicles() { return _vehicles.Values; }


        public bool Park(ParkingVehicle vehicle, int slot)
        {
            if (slot < 1 || slot > TotalSlots) return false;
            if (_occupied[slot]) return false;

            _occupied[slot]  = true;
            _vehicles[slot]  = vehicle;
            return true;
        }


        public ParkingVehicle Release(int slot)
        {
            if (!_occupied[slot]) return null;

            ParkingVehicle v = _vehicles[slot];
            _occupied[slot]  = false;
            _vehicles.Remove(slot);
            return v;
        }

        public List<SlotStatus> GetSlotStatuses()
        {
            List<SlotStatus> list = new List<SlotStatus>();
            for (int i = 1; i <= TotalSlots; i++)
            {
                SlotStatus s = new SlotStatus();
                s.SlotNumber  = i;
                s.IsOccupied  = _occupied[i];
                s.PlateNumber = _vehicles.ContainsKey(i) ? _vehicles[i].PlateNumber : "";
                list.Add(s);
            }
            return list;
        }
    }

    public struct SlotStatus
    {
        public int    SlotNumber;
        public bool   IsOccupied;
        public string PlateNumber;
    }
}
