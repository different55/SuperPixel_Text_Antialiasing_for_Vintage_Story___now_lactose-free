using System;
using HarmonyLib;
using JetBrains.Annotations;
using Vintagestory.API.Common;

namespace TextAA;
[UsedImplicitly(ImplicitUseKindFlags.InstantiatedNoFixedConstructorSignature)]
public class Core : ModSystem
{
    public static ILogger Logger { get; private set; }
    public static Harmony HarmonyInstance { get; private set; }
    
    private const string ConfigName = "TextAA.json";
    public static Config Config { get; private set; }
    

    public override void StartPre(ICoreAPI api)
    {
        base.StartPre(api);
        Logger = Mod.Logger;
        HarmonyInstance = new Harmony(Mod.Info.ModID);
        HarmonyInstance.PatchAll();
        Harmony.DEBUG = true;
        Logger.Debug("[TextAA] " + (Harmony.HasAnyPatches(Mod.Info.ModID) ? "Patches found!" : "No patches found!"));
        Logger.Debug("[TextAA] Harmony patches applied.");
        
        try
        {
            Config = api.LoadModConfig<Config>(ConfigName);
            if (Config == null)
            {
                Config = new Config();
                Logger.VerboseDebug("[TextAA] Config file not found, creating a new one...");
            }

            api.StoreModConfig(Config, ConfigName);
        }
        catch (Exception e)
        {
            Logger.Error("[TextAA] Failed to load config, you probably made a typo: {0}", e);
            Config = new Config();
        }
    }

    public override void Dispose()
    {
        HarmonyInstance?.UnpatchAll(Mod.Info.ModID);
        HarmonyInstance = null;
        Logger = null;
        Config = null;
        base.Dispose();
    }
}
