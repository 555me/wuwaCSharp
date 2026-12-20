using System;

public sealed class DiceGameEntryState : IStaticVariableResetter
{
	public static DiceGameEntryContext? Current { get; internal set; }

	static DiceGameEntryState()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Current = null;
	}

	public static void ResetStaticDefaultValue()
	{
		Current = null;
	}

	public static void Clear()
	{
		Current = null;
	}
}
