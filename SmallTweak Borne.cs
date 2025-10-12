using BepInEx;
using BepInEx.Logging;
using SmallTweak_Borne.PATCHES;
using HarmonyLib;
using SmallTweak_Hydra.Configuration;

namespace SmallTweak_Borne
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("cyantist.inscryption.api")]
    public class SmallTweak_Borne : BaseUnityPlugin
    {
        // --------------------------------------------------------------------------------------------------------------------------------------------------

        // These are variables that exist everywhere in the entire class.
        public const string PluginGuid = "creator.SmallTweak.Borne";
        public const string PluginName = "Smalltweak Borne";
        public const string PluginVersion = "1.1.0";
        public const string PluginPrefix = "Smalltweak_Borne";

        // Define a Manual Log Source
        public static ManualLogSource Log = new ManualLogSource(PluginName);

        // Declare Harmony here for future Harmony patches. You'll use Harmony to patch the game's code outside of the scope of the API.
        public static Harmony harmony = new(PluginGuid);

        public void Awake()
        {
            InitConfig.Config = Config;
            InitConfig.Init();
            harmony.PatchAll(typeof(PlayablePatches));
            harmony.PatchAll(typeof(BorneRulebookPatches));
            Logger.LogMessage($"{PluginGuid}: Loaded Mod: {PluginName} - {PluginVersion}");
        }
    }
}