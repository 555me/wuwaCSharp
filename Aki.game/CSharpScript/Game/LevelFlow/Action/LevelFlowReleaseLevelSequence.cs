namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowReleaseLevelSequence : LevelFlowActionBase
{
	private string SequencePath = string.Empty;

	public LevelFlowReleaseLevelSequence Init(string sequencePath)
	{
		SequencePath = sequencePath;
		return this;
	}

	protected override void OnExecute()
	{
		LevelFlowResourceManager.ReleaseSequence(SequencePath);
		FinishExecute(isSuccess: true);
	}
}
