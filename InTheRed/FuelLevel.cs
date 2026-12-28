using System.Collections.Generic;
using Model;
using Model.Definition.Data;
using Model.Ops;
using UnityEngine;

namespace InTheRed
{
    internal static class FuelLevel
    {
        private const string WaterLoadId = "rr/water";

        // Returns the lowest fuel/water fill ratio (0..1) for this locomotive,
        // or -1 if the locomotive has no fuel/water slots to monitor.
        public static float LowestRatio(BaseLocomotive engine)
        {
            if (engine == null)
                return -1f;

            string fuelLoadId = (engine.Definition as LocomotiveDefinition)?.FuelLoadId;

            if (engine is SteamLocomotive steam)
            {
                Car fuelCar = FindSteamFuelCar(steam);
                if (fuelCar == null)
                    return 0f;

                float lowest = -1f;
                if (!string.IsNullOrEmpty(fuelLoadId))
                    lowest = MinValid(lowest, SlotRatio(fuelCar, steam, fuelLoadId));
                lowest = MinValid(lowest, SlotRatio(fuelCar, steam, WaterLoadId));
                return lowest;
            }

            if (!string.IsNullOrEmpty(fuelLoadId))
                return SlotRatio(engine, null, fuelLoadId);

            return -1f;
        }

        private static Car FindSteamFuelCar(SteamLocomotive steam)
        {
            if (!steam.hasTender)
                return steam;

            if (steam.TryGetAdjacentCar(steam.EndToLogical(Car.End.R), out Car rear) && rear.CarType.IsTender)
                return rear;

            if (steam.TryGetAdjacentCar(steam.EndToLogical(Car.End.F), out Car front) && front.CarType.IsTender)
                return front;

            return null;
        }

        private static float SlotRatio(Car primary, Car fallback, string loadId)
        {
            float ratio = SlotRatioOnCar(primary, loadId);
            if (ratio >= 0f || fallback == null || fallback == primary)
                return ratio;
            return SlotRatioOnCar(fallback, loadId);
        }

        private static float SlotRatioOnCar(Car car, string loadId)
        {
            List<LoadSlot> slots = car?.Definition?.LoadSlots;
            if (slots == null)
                return -1f;

            for (int i = 0; i < slots.Count; i++)
            {
                LoadSlot slot = slots[i];
                if (slot.RequiredLoadIdentifier != loadId)
                    continue;
                float capacity = slot.CalculateMaximumCapacity(loadId, car);
                if (capacity <= 0f)
                    continue;
                CarLoadInfo? info = car.GetLoadInfo(i);
                return Mathf.Clamp01((info?.Quantity ?? 0f) / capacity);
            }

            return -1f;
        }

        private static float MinValid(float a, float b)
        {
            if (a < 0f) return b;
            if (b < 0f) return a;
            return Mathf.Min(a, b);
        }
    }
}
