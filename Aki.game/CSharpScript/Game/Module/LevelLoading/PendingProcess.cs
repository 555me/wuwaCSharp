namespace CSharpScript.Game.Module.LevelLoading;

public class PendingProcess<T>
{
	public int ProcessId;

	public T ProcessType { get; }

	public PendingProcess(T processType)
	{
		ProcessId = ++PendingProcessDefine.Id;
		ProcessType = processType;
	}
}
