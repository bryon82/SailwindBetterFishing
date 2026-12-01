using HarmonyLib;

namespace BetterFishing
{
    internal class HatchetPatches
    {
        [HarmonyPatch(typeof(ShipItemAxe), "ChopItem")]
        private class HatchetChopSealingNailsPatches
        {
            public static bool Prefix(ShipItem item)
            {
                if (item is ShipItemSealingNails && item.amount > 0f)
                {
                    NotificationUi.instance.ShowNotification("Box must be empty.");
                    return false;
                }
                return true;
            }
        }
    }
}
