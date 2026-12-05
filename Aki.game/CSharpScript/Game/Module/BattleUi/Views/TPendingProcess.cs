using System;

namespace CSharpScript.Game.Module.BattleUi.Views;

public abstract class TPendingProcess : IStaticVariableResetter
{
	private static int Id;

	public readonly int ProcessId;

	public abstract EMissionProcessType ProcessType { get; }

	public abstract bool IsSkipAnim { get; }

	protected TPendingProcess()
	{
		ProcessId = ++Id;
	}

	static TPendingProcess()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Id = 0;
	}

	public static void ResetStaticDefaultValue()
	{
		Id = 0;
	}
}
