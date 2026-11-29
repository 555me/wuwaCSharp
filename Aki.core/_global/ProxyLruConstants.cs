using System;

public class ProxyLruConstants : IStaticVariableResetter
{
	public static bool ProxyLruEnable;

	static ProxyLruConstants()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ProxyLruEnable = true;
	}

	public static void ResetStaticDefaultValue()
	{
		ProxyLruEnable = true;
	}
}
