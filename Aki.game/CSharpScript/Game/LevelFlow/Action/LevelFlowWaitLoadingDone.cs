namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitLoadingDone : LevelFlowActionBase
{
	protected override void OnExecute()
	{
		if (!LoadingModel.Instance.IsLoading)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnTick(float delta)
	{
		if (!LoadingModel.Instance.IsLoading)
		{
			FinishExecute(isSuccess: true);
		}
	}
}
