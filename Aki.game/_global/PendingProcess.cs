using System;

public abstract class PendingProcess : IStaticVariableResetter
{
	public static int Id;

	public int ProcessId;

	public bool Finished;

	public EProcessType ProcessType;

	static PendingProcess()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		Id = 0;
	}

	protected PendingProcess(EProcessType processType)
	{
		ProcessType = processType;
		ProcessId = ++Id;
	}
}
