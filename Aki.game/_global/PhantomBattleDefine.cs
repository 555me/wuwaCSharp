using System;

public class PhantomBattleDefine : IStaticVariableResetter
{
	public enum ETipsType
	{
		Preview,
		Equip
	}

	public const int MINEXP = 20;

	public const int PROPOFFSET = 10000;

	public const int BLACKSTONEIDNUM = 2;

	public const int MAX_EQUIP_COUNT = 5;

	public static int[] costListRecommendHighLevel;

	public static int[] costListRecommendLowLevel;

	static PhantomBattleDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void ResetStaticDefaultValue()
	{
		costListRecommendHighLevel = null;
		costListRecommendLowLevel = null;
	}

	public static void CreateStaticDefaultValue()
	{
		costListRecommendHighLevel = new int[5] { 4, 3, 3, 1, 1 };
		costListRecommendLowLevel = new int[5] { 4, 3, 1, 1, 1 };
	}
}
