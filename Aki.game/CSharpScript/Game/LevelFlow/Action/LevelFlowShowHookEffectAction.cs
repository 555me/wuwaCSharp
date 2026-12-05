namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowShowHookEffectAction : LevelFlowActionBase
{
	private int EntityId;

	private string TargetTag = string.Empty;

	private int CueId;

	public LevelFlowShowHookEffectAction Init(int entityId, string targetTag, int cueId)
	{
		EntityId = entityId;
		TargetTag = targetTag;
		CueId = cueId;
		return this;
	}

	protected override void OnExecute()
	{
		LevelFlowResourceManager.ShowHookEffect(EntityId, TargetTag, CueId);
		FinishExecute(isSuccess: true);
	}
}
