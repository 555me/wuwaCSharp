namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowHideHookEffectAction : LevelFlowActionBase
{
	private int EntityId;

	public LevelFlowHideHookEffectAction Init(int entityId)
	{
		EntityId = entityId;
		return this;
	}

	protected override void OnExecute()
	{
		LevelFlowResourceManager.HideHookEffect(EntityId);
		FinishExecute(isSuccess: true);
	}
}
