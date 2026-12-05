using System;

public class CurrentRoleIdHolder : IStaticVariableResetter
{
	public static int currentRoleId;

	static CurrentRoleIdHolder()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		currentRoleId = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		currentRoleId = 0;
	}
}
