using System;

namespace GuideLineProcess;

public class PendingProcess : IStaticVariableResetter
{
	public static int Id;

	public int ProcessId;

	public bool Finished;

	public readonly EProcessType ProcessType;

	public PendingProcess(EProcessType processType)
	{
		ProcessType = processType;
		ProcessId = ++Id;
	}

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
}
