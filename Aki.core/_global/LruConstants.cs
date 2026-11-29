using System;

public class LruConstants : IStaticVariableResetter
{
	public static bool IsLruEnabledGlobal;

	static LruConstants()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		IsLruEnabledGlobal = true;
	}

	public static void ResetStaticDefaultValue()
	{
		IsLruEnabledGlobal = true;
	}
}
