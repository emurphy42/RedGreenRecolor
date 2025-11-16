using Microsoft.Xna.Framework;
using StardewValley;

namespace RedGreenRecolor
{
    internal class ObjectPatches
    {
        // initialized by ModEntry.cs
        public static ModEntry ModInstance;
        public static ModConfig Config;

        public static bool Utility_getRedToGreenLerpColor_Prefix(float power, ref Color __result)
        {
            __result = new Color(
                Utility.Clamp((int)Utility.Lerp((float)Config.RedWeightLow, (float)Config.RedWeightHigh, power), 0, byte.MaxValue),
                Utility.Clamp((int)Utility.Lerp((float)Config.GreenWeightLow, (float)Config.GreenWeightHigh, power), 0, byte.MaxValue),
                Utility.Clamp((int)Utility.Lerp((float)Config.BlueWeightLow, (float)Config.BlueWeightHigh, power), 0, byte.MaxValue)
            );
            return false; // skip base-game function
        }
    }
}
