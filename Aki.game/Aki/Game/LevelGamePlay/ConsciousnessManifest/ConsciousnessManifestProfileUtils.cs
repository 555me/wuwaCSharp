using AkiClient.Game.Aki.GamePlay.ConsciousnessManifest;

namespace Aki.Game.LevelGamePlay.ConsciousnessManifest;

public static class ConsciousnessManifestProfileUtils
{
	public static EConsciousnessManifestMode GetMode(PDA_ConsciousnessManifestProfile_C profile)
	{
		if (!(profile is PDA_ConsciousnessManifestBubbleEnergyProfile_C))
		{
			if (!(profile is PDA_ConsciousnessManifestBubbleProfile_C))
			{
				if (!(profile is PDA_ConsciousnessManifestJellyfishProfile_C))
				{
					if (profile is PDA_ConsciousnessManifestFishProfile_C)
					{
						return EConsciousnessManifestMode.Fish;
					}
					return EConsciousnessManifestMode.None;
				}
				return EConsciousnessManifestMode.Jellyfish;
			}
			return EConsciousnessManifestMode.Bubble;
		}
		return EConsciousnessManifestMode.BubbleEnergy;
	}
}
