using System;

public class HudUnitUtils : IStaticVariableResetter
{
	public static HudUnitPositionUtil PositionUtil;

	static HudUnitUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PositionUtil = new HudUnitPositionUtil();
	}

	public static void ResetStaticDefaultValue()
	{
		PositionUtil = null;
	}
}
