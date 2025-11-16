using GenericModConfigMenu;
using HarmonyLib;
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace RedGreenRecolor
{
    public class ModEntry : Mod
    {
        /*********
        ** Properties
        *********/
        /// <summary>The mod configuration from the player.</summary>
        private ModConfig Config;

        /*********
        ** Public methods
        *********/
        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            this.Config = this.Helper.ReadConfig<ModConfig>();

            Helper.Events.GameLoop.GameLaunched += (e, a) => OnGameLaunched(e, a);

            ObjectPatches.ModInstance = this;
            ObjectPatches.Config = this.Config;

            var harmony = new Harmony(this.ModManifest.UniqueID);

            harmony.Patch(
                original: AccessTools.Method(typeof(StardewValley.Utility), nameof(StardewValley.Utility.getRedToGreenLerpColor)),
                prefix: new HarmonyMethod(typeof(ObjectPatches), nameof(ObjectPatches.Utility_getRedToGreenLerpColor_Prefix))
            );
        }

        /// <summary>Initial setup - Add to Generic Mod Config Menu</summary>
        private void OnGameLaunched(object sender, GameLaunchedEventArgs e)
        {
            // get Generic Mod Config Menu's API (if it's installed)
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
            {
                return;
            }

            // register mod

            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

            // add config options

            configMenu.AddSectionTitle(
                mod: this.ModManifest,
                text: () => Helper.Translation.Get("Options_Intro_Name")
            );

            configMenu.AddSectionTitle(
                mod: this.ModManifest,
                text: () => Helper.Translation.Get("Options_High_Name")
            );

            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Red_Name"),
                getValue: () => this.Config.RedWeightHigh,
                setValue: value => this.Config.RedWeightHigh = (int)value
            );
            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Green_Name"),
                getValue: () => this.Config.GreenWeightHigh,
                setValue: value => this.Config.GreenWeightHigh = (int)value
            );
            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Blue_Name"),
                getValue: () => this.Config.BlueWeightHigh,
                setValue: value => this.Config.BlueWeightHigh = (int)value
            );

            configMenu.AddSectionTitle(
                mod: this.ModManifest,
                text: () => Helper.Translation.Get("Options_Low_Name")
            );

            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Red_Name"),
                getValue: () => this.Config.RedWeightLow,
                setValue: value => this.Config.RedWeightLow = (int)value
            );
            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Green_Name"),
                getValue: () => this.Config.GreenWeightLow,
                setValue: value => this.Config.GreenWeightLow = (int)value
            );
            configMenu.AddNumberOption(
                mod: this.ModManifest,
                name: () => Helper.Translation.Get("Options_Blue_Name"),
                getValue: () => this.Config.BlueWeightLow,
                setValue: value => this.Config.BlueWeightLow = (int)value
            );
        }
    }
}