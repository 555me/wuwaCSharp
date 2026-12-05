namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowTeleportAction : LevelFlowActionBase
{
	private int TargetEntityId;

	public LevelFlowTeleportAction Init(int targetEntityId)
	{
		TargetEntityId = targetEntityId;
		return this;
	}

	protected override void OnExecute()
	{
		if (LevelFlowModel.Instance.IsEnd)
		{
			FinishExecute(isSuccess: true);
		}
		else
		{
			LevelFlowController.Instance.LevelFlowTeleportRequest(TargetEntityId, FinishExecute);
		}
	}
}
