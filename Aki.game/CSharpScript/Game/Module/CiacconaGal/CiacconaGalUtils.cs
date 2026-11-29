using Aki.Config;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalUtils
{
	public static float GetAvgSkippingTime()
	{
		return ConfigCommonParamById.GetFloatConfig("CiacconaAvgSkippingTime") ?? 1f;
	}

	public static float GetAvgCoolDownTime()
	{
		return ConfigCommonParamById.GetFloatConfig("CiacconaAvgCoolDownTime") ?? 1f;
	}

	public static float GetAvgTextAnimShortenTime()
	{
		return ConfigCommonParamById.GetFloatConfig("CiacconaAvgTextAnimShortenTime") ?? 1f;
	}

	public static float GetAvgSubEndingDelayTime()
	{
		return ConfigCommonParamById.GetFloatConfig("CiacconaAvgSubEndingDelay") ?? 1f;
	}

	public static float GetAvgChoiceProtectingTime()
	{
		return ConfigCommonParamById.GetFloatConfig("CiacconaAvgChoiceProtectingTime") ?? 1f;
	}
}
