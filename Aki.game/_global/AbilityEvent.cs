using System;

public class AbilityEvent : IStaticVariableResetter
{
	public const long DEFAULT_KEY = 0L;

	public static AbilityEventInstance Instance;

	static AbilityEvent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Instance = new AbilityEventInstance();
	}

	public static void ResetStaticDefaultValue()
	{
		Instance = null;
	}
}
