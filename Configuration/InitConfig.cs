using BepInEx.Configuration;

namespace SmallTweak_Hydra.Configuration
{
	public class InitConfig
	{
		public static ConfigFile Config;
        
		// Config Vars
		public static ConfigEntry<bool> AirborneAttackAirborne;
		public static ConfigEntry<bool> WaterborneAttackWaterborne;

		public static void Init()
		{
			// Base
			AirborneAttackAirborne = Config.Bind<bool>("Configs",
				$"Should Airbornes attack Airbornes?",
				true,
				"Essentially a toggle for whether or not Airbornes should attack other Airbornes."
				);
			WaterborneAttackWaterborne = Config.Bind<bool>("Configs",
				$"Should Waterbornes attack Waterbornes?",
				true,
				"Essentially a toggle for whether or not Waterbornes should attack other Waterbornes."
			);
		}
	}
}