namespace CSharpScript.Game.Module.RecallQuest;

public class RecallData
{
	public int RecallId;

	public ERecallStatus Status;

	public RecallData(int recallId, ERecallStatus status)
	{
		RecallId = recallId;
		Status = status;
	}
}
