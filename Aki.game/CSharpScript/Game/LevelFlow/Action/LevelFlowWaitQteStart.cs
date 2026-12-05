using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitQteStart : LevelFlowActionBase
{
	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int?>(EEventName.CommonQteStart, OnCommonQteStart);
	}

	protected override void OnExecute()
	{
		if (LevelFlowModel.Instance.IsEnd)
		{
			FinishExecute(isSuccess: true);
		}
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int?>(EEventName.CommonQteStart, OnCommonQteStart);
	}

	private void OnCommonQteStart(int? handleId)
	{
		FinishExecute(isSuccess: true);
	}
}
