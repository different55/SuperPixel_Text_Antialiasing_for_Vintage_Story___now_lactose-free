using Cairo;
using HarmonyLib;
using Vintagestory.API.Client;

namespace TextAA;

[HarmonyPatch(typeof(CairoFont), nameof(CairoFont.SetupContext))]
public class CairoPatch
{
    public static void Postfix(CairoFont __instance, FontOptions ___CairoFontOptions, Context ctx)
    {
        ___CairoFontOptions.Antialias = Core.Config.Mode;
        ctx.FontOptions = ___CairoFontOptions;
        // Core.Logger.Debug("[TextAA] Setting font antialiasing to: {0}", Core.Config.Mode);
    }
}
